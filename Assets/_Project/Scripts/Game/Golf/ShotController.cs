using System;
using System.Collections.Generic;
using Project3DGP.Core.Gauges;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project3DGP.Game.Golf
{
    /// <summary>
    /// The shot sequence (#15, architecture §3 and §4.2):
    ///   Aiming   : the power marker runs up and down (Core PingPongGauge); the aim follows the camera's yaw
    ///   click    : power = marker position, direction = random inside the club's cone, ball.Hit(velocity)
    ///   InFlight : clicks are ignored until the ball raises CameToRest, then back to Aiming
    /// Club switching (#16): keys 1-3 pick a slot, the wheel steps through the list (wrapping around).
    /// Only while Aiming: the club can't change in mid-flight.
    /// Leveling (#70): with a GameSession, the clubs are its unlocked ones (in slot order) and grow when a level-up
    /// unlocks one; the Inspector list is only used where there is no session (test areas).
    /// </summary>
    public class ShotController : MonoBehaviour
    {
        [SerializeField] GolfInput input;
        [SerializeField] GolfBall ball;
        [Tooltip("Clubs the player can use when there is no GameSession (or Clubs From Session is off). The first one is selected at start.")]
        [SerializeField] List<ClubProfile> clubs = new();
        [Tooltip("On = use GameSession's unlocked clubs (#70) when a session exists.")]
        [SerializeField] bool clubsFromSession = true;

        GameSession _session;
        // Unlocked skills (#158) scale the club's Control and Accuracy; 1 = no skill.
        float _markerCycleScale = 1f;
        float _aimConeScale = 1f;

        readonly PingPongGauge _marker = new();
        bool _pointerOverUi;   // a click on a HUD button (e.g. Menu) must not also shoot

        public ShotPhase Phase { get; private set; } = ShotPhase.Aiming;
        public ClubProfile CurrentClub { get; private set; }
        public IReadOnlyList<ClubProfile> AvailableClubs => clubs;
        /// <summary>Power marker position 0..1 for the HUD power meter.</summary>
        public float PowerMarker01 => _marker.Value01;
        /// <summary>The current club's aim cone (full width, degrees), narrowed by unlocked skills (#158). The AimCone draws it.</summary>
        public float AimConeDegrees => CurrentClub != null ? CurrentClub.AimConeDegrees * _aimConeScale : 0f;
        /// <summary>Seconds for one up-and-down of the power marker: the club's, slowed by unlocked skills (#158).</summary>
        public float MarkerCycleSeconds => CurrentClub != null ? CurrentClub.MarkerCycleSeconds * _markerCycleScale : 0f;
        /// <summary>LevelManager turns it off on complete / fail / pause.</summary>
        public bool InputEnabled { get; set; } = true;
        // Where the player is aiming now (degrees). TEMP(#19): replace with CameraRig.AimYaw. Internal on purpose:
        // not part of the §4.2 contract, other code should read CameraRig.AimYaw.
        internal float AimYaw => TemporaryAimYaw.FromMainCamera();

        public event Action<ShotPhase> PhaseChanged;
        public event Action<ClubProfile> ClubChanged;
        /// <summary>Danger deducts time, Score counts a stroke, the avatar swings.</summary>
        public event Action<ShotInfo> ShotTaken;

        void Awake()
        {
            if (clubs.Count > 0)
                SelectClub(clubs[0]);
        }

        // Start, not Awake: the scene's GameSession has woken up by then.
        void Start()
        {
            if (!clubsFromSession || GameSession.Instance == null)
                return;
            _session = GameSession.Instance;
            _session.Changed += SyncClubsFromSession;
            SyncClubsFromSession();
        }

        void OnDestroy()
        {
            if (_session != null)
                _session.Changed -= SyncClubsFromSession;
        }

        void SyncClubsFromSession()
        {
            ApplySkills();
            if (_session.UnlockedClubs.Count == 0)
                return;   // a session without clubs: keep the Inspector list
            clubs = new List<ClubProfile>(_session.UnlockedClubs);
            if (!clubs.Contains(CurrentClub))
                SelectClub(clubs[0]);
        }

        void OnEnable()
        {
            input.Acquire();
            input.Shoot += OnShoot;
            input.ClubSlotSelected += OnClubSlotSelected;
            input.ClubCycled += OnClubCycled;
            ball.CameToRest += OnBallCameToRest;
            if (Phase == ShotPhase.Aiming)
                _marker.Begin();
        }

        void OnDisable()
        {
            input.Shoot -= OnShoot;
            input.ClubSlotSelected -= OnClubSlotSelected;
            input.ClubCycled -= OnClubCycled;
            input.Release();
            ball.CameToRest -= OnBallCameToRest;
        }

        void Update()
        {
            if (InputEnabled)   // input off (walking to the exit, game over, demo shot): the meter waits
                _marker.Tick(Time.deltaTime);
            // Read here, not in OnShoot: the Input System UI module can't answer during input callbacks.
            _pointerOverUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        public void SelectClub(ClubProfile club)
        {
            if (club == null || club == CurrentClub)
                return;
            CurrentClub = club;
            ApplyMarkerSpeed();
            ClubChanged?.Invoke(club);
        }

        // Control: the club (and Steady Paws, #158) decides how fast the marker runs (one up-and-down = MarkerCycleSeconds).
        void ApplyMarkerSpeed()
        {
            if (CurrentClub != null)
                _marker.CyclesPerSecond = 1f / Mathf.Max(0.1f, MarkerCycleSeconds);
        }

        // Skills (#158): multiply the effects of every unlocked skill (a level-up raises GameSession.Changed).
        void ApplySkills()
        {
            _markerCycleScale = 1f;
            _aimConeScale = 1f;
            foreach (var skill in _session.UnlockedSkills)
            {
                _markerCycleScale *= skill.MarkerCycleScale;
                _aimConeScale *= skill.AimConeScale;
            }
            ApplyMarkerSpeed();
        }

        /// <summary>Clubs can change only while aiming (keys, wheel, the HUD club panel).</summary>
        public bool CanChangeClub => InputEnabled && Phase == ShotPhase.Aiming && clubs.Count > 0;

        // Keys 1-3 -> slot 0-2. A slot without a club (e.g. still locked, #70) is ignored.
        void OnClubSlotSelected(int slot)
        {
            if (CanChangeClub && slot >= 0 && slot < clubs.Count)
                SelectClub(clubs[slot]);
        }

        // Wheel: step -1 / +1 through the list. The modulo wraps around: next after the last is the first.
        void OnClubCycled(int step)
        {
            if (!CanChangeClub)
                return;
            var index = clubs.IndexOf(CurrentClub);
            var next = ((index + step) % clubs.Count + clubs.Count) % clubs.Count;   // "+ Count" keeps it positive
            SelectClub(clubs[next]);
        }

        void OnShoot()
        {
            if (!InputEnabled || _pointerOverUi || Phase != ShotPhase.Aiming || !ball.IsAtRest || CurrentClub == null)
                return;

            var power = _marker.Stop();                       // the player's timing = the power
            var aimYaw = AimYaw;
            var spread = UnityEngine.Random.Range(-1f, 1f);   // accuracy: somewhere inside the cone
            var velocity = ShotMath.Velocity(CurrentClub, AimConeDegrees, aimYaw, power, spread);

            SetPhase(ShotPhase.InFlight);
            ball.Hit(velocity);
            ShotTaken?.Invoke(new ShotInfo(CurrentClub, aimYaw, power, velocity));
        }

        /// <summary>
        /// Dev cheat (GodKeys F5 demo, #143): a perfect shot into target with the current club. Same events as a
        /// click (ShotTaken: swing, sound, stroke); the ball leaves after launchDelay (the swing's impact) and flies a
        /// scripted arc (GolfBall.FlyTo), then comes to rest there and landed is called. Ignores InputEnabled.
        /// False if no shot is possible now (ball moving, no club).
        /// </summary>
        public bool TakeScriptedShot(Vector3 target, float launchDelay, Action landed = null)
        {
            if (Phase != ShotPhase.Aiming || !ball.IsAtRest || CurrentClub == null)
                return false;
            var from = ball.Position;
            var flat = target - from;
            flat.y = 0f;
            var distance = flat.magnitude;
            var seconds = Mathf.Clamp(distance / 12f, 0.8f, 3.5f);   // about 12 m/s across the ground
            var apex = Mathf.Clamp(distance * 0.3f, 1.5f, 12f);
            var aimYaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
            var velocity = (target - from) / seconds + Vector3.up * (4f * apex / seconds);   // the arc's launch velocity

            _marker.Stop();
            SetPhase(ShotPhase.InFlight);
            ball.FlyTo(target, launchDelay, seconds, apex, landed);
            ShotTaken?.Invoke(new ShotInfo(CurrentClub, aimYaw, 1f, velocity));
            return true;
        }

        void OnBallCameToRest()
        {
            if (Phase != ShotPhase.InFlight)
                return;
            SetPhase(ShotPhase.Aiming);
            _marker.Begin();
        }

        void SetPhase(ShotPhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }

        /// <summary>For tests: wire the references before the object is activated.</summary>
        internal void Configure(GolfInput golfInput, GolfBall golfBall, IEnumerable<ClubProfile> clubList)
        {
            input = golfInput;
            ball = golfBall;
            clubs = new List<ClubProfile>(clubList);
        }

        internal float MarkerPhase => _marker.Phase;

        internal void RestoreShot(string clubName, float markerPhase, bool inFlight)
        {
            SelectClub(clubs.Find(club => club != null && club.name == clubName));
            _marker.Restore(markerPhase, !inFlight);
            SetPhase(inFlight ? ShotPhase.InFlight : ShotPhase.Aiming);
        }
    }
}
