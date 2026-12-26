using System;
using System.Collections;
using System.Collections.Generic;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using UnityEngine;

namespace Project3DGP.Game.Showcase
{
    /// <summary>What the sound stage acts out for a sound (its trigger event in the game).</summary>
    public enum SoundAction
    {
        None, SwingClub, SwingHammer, SwingTap, BallLand, BallHitHard, OutOfBounds, Footsteps, Goal, GateOpen, XpSeed,
        LevelUp, TimeUp, PondSplash, CatSuspicious, CatWake,
        // L2 and L3: acted out by a PropAct on the desert and lake sets. Append only (saved in the scene as numbers).
        GolemNotice, GolemKick, DesertGate, StormWind, DesertWin, IceFracture, SnowCatch, SwitchChime, PatrolResume,
        IceSteps, SnowSteps, LakeWin, SandSteps, SandLand, IceLand,
    }

    /// <summary>
    /// An event on the desert or lake set of the sound stage. In order, each step only if its field is set: the
    /// hamster stands at AvatarAt (and walks to WalkTo), the ball starts at BallFrom and flies to BallTo, the character
    /// plays Trigger; after SoundDelay the sound plays, together with the effect, the moving prop, the cracks and the
    /// ball's way out (BallAfter).
    /// </summary>
    [Serializable]
    public class PropAct
    {
        public SoundAction Action;
        public Transform AvatarAt, WalkTo;
        public Transform BallFrom, BallTo, BallAfter;
        public float Apex = 1.5f;
        public Animator Animator;
        [Tooltip("Animator trigger, or empty.")]
        public string Trigger = "";
        [Tooltip("Animator Speed while the prop moves (the golem's walk).")]
        public float WalkSpeed;
        public float SoundDelay;
        public ParticleSystem Effect;
        [Tooltip("Particles to emit; 0 = play the effect.")]
        public int EmitCount;
        public Transform Mover;
        [Tooltip("World space.")]
        public Vector3 MoveBy;
        public Vector3 TurnBy;
        public float MoveSeconds = 1f;
        public Renderer[] Cracks = Array.Empty<Renderer>();
        public float HoldSeconds = 1.5f;
    }

    /// <summary>
    /// The sets for the sound recording scene (a garden; a desert and a lake corner for the L2 / L3 sounds, see PropAct)
    ///  (#54; Form A: show the event that triggers each sound). Acts out
    /// one event at a time and plays the sound at the moment it happens in the game: the hamster swings the club
    /// (sound at the impact), the ball lands, hits the wall, splashes into the pond, drops into the cup, collects a seed;
    /// the hamster walks (a footstep every few steps), cheers, gets scared; the cat twitches or wakes; the gate's portal
    /// opens and glows. The camera glides to each event (Views). Used by SoundShowcase; everything resets before the
    /// next event, so any sound can be replayed. Built by Magic > Showcase > Build Sound Effects Scene.
    /// </summary>
    public class SoundStage : MonoBehaviour
    {
        /// <summary>Where the camera looks for an action (None = the default view).</summary>
        [Serializable]
        public class View
        {
            public SoundAction Action;
            public Transform Focus;
            public Vector3 Offset = new(0f, 1.5f, -4f);
        }

        [Tooltip("The camera to move. Empty = the main camera.")]
        [SerializeField] Transform cameraTransform;
        [SerializeField] List<View> views = new();
        [SerializeField] float glideSeconds = 0.8f;

        [Header("Hamster and ball")]
        [SerializeField] GolferAvatar avatar;
        [SerializeField] GolfBall ball;
        [Tooltip("The hamster's facing at the tee (degrees around Y).")]
        [SerializeField] float teeYaw = 90f;
        [Tooltip("One club per swing style (Club, Hammer, Tap).")]
        [SerializeField] ClubProfile[] clubs = Array.Empty<ClubProfile>();

        [Header("Where the ball goes")]
        [SerializeField] Transform landSpot;
        [SerializeField] Transform hardSpot;
        [SerializeField] Transform outSpot;
        [SerializeField] Transform cupSpot;
        [SerializeField] Transform pondSpot;
        [SerializeField] Transform walkSpot;

        [Header("Props")]
        [SerializeField] Transform seed;
        [SerializeField] GardenCat cat;
        [SerializeField] GameObject[] portalOpen = Array.Empty<GameObject>();
        [SerializeField] GameObject[] portalClosed = Array.Empty<GameObject>();
        [SerializeField] Light portalGlow;
        [SerializeField] ParticleSystem sparks;
        [SerializeField] ParticleSystem splash;
        [SerializeField] ParticleSystem confetti;

        [Header("Desert and lake sets")]
        [SerializeField] List<PropAct> acts = new();

        const float SwingImpactDelay = 0.4f;   // as GodKeys: the club meets the ball

        Vector3 _tee, _stand;   // the ball on the tee; where the hamster stands to hit it
        Animator _avatarAnimator;
        float _glowIntensity;
        bool _avatarPosed;
        Coroutine _running;
        Vector3 _cameraVelocity;
        SoundAction _action;
        PropAct _act;                       // the running or last act, to undo it
        Vector3 _moverPosition;
        Quaternion _moverRotation;

        const float CutDistance = 12f;      // further apart than this: cut instead of gliding

        public bool IsBusy => _running != null;

        void Awake()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            _tee = ball.Position;
            _avatarAnimator = avatar.GetComponentInChildren<Animator>();
            if (portalGlow != null)
                _glowIntensity = portalGlow.intensity;
        }

        void Start()
        {
            if (clubs.Length > 0)
                avatar.SetTool(clubs[0]);
            ResetStage();
            SnapCamera();
        }

        void Update()
        {
            if (seed != null && seed.gameObject.activeSelf)
                seed.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
            if (_action == SoundAction.GateOpen && portalGlow != null && portalGlow.enabled)
                portalGlow.intensity = _glowIntensity * (1f + 0.15f * Mathf.Sin(Time.time * 2f * Mathf.PI * 0.5f));
        }

        /// <summary>
        /// Resets the set, then acts out the action; playSound is called at the moment the game plays the sound
        /// (several times for footsteps). IsBusy stays true until the action is over.
        /// </summary>
        public void Perform(SoundAction action, Action playSound, float stepDistance = 0.7f)
        {
            if (_running != null)
                StopCoroutine(_running);
            _running = null;
            ResetStage();
            _action = action;
            CutToView();
            if (action == SoundAction.None)
            {
                playSound?.Invoke();
                return;
            }
            _running = StartCoroutine(Run(action, playSound ?? (() => { }), Mathf.Max(0.2f, stepDistance)));
        }

        IEnumerator Run(SoundAction action, Action playSound, float stepDistance)
        {
            yield return new WaitForSeconds(0.5f);   // let the camera arrive
            var act = acts.Find(a => a.Action == action);
            if (act != null)
            {
                yield return Act(act, playSound, stepDistance);
                _running = null;
                yield break;
            }
            switch (action)
            {
                case SoundAction.SwingClub: yield return Swing(SwingStyle.Club, playSound); break;
                case SoundAction.SwingHammer: yield return Swing(SwingStyle.Hammer, playSound); break;
                case SoundAction.SwingTap: yield return Swing(SwingStyle.Tap, playSound); break;
                case SoundAction.BallLand:
                    yield return Fly(landSpot.position, 1.1f, 2.2f);
                    playSound();
                    yield return Wait(1.2f);
                    break;
                case SoundAction.BallHitHard:
                    yield return Fly(hardSpot.position, 0.7f, 0.6f);
                    playSound();
                    var back = (_tee - hardSpot.position);
                    back.y = 0f;
                    yield return Fly(Ground(hardSpot.position + back.normalized * 0.4f), 0.35f, 0.15f);
                    yield return Wait(1.2f);
                    break;
                case SoundAction.OutOfBounds:
                    yield return Fly(outSpot.position, 1.3f, 2.5f);
                    playSound();
                    yield return Wait(0.4f);
                    ReturnBall();   // the game puts the ball back on the last valid ground
                    yield return Wait(1.2f);
                    break;
                case SoundAction.Footsteps:
                    yield return Walk(walkSpot.position, playSound, stepDistance);
                    yield return Walk(_stand, playSound, stepDistance);
                    avatar.TeleportTo(_tee, teeYaw);
                    yield return Wait(0.5f);
                    break;
                case SoundAction.Goal:
                    yield return Fly(cupSpot.position, 1.4f, 2.2f);
                    playSound();
                    EffectUtil.PlayAt(confetti, cupSpot.position);
                    yield return Wait(2.5f);
                    break;
                case SoundAction.GateOpen:
                    SetPortal(true);
                    playSound();
                    yield return GlowUp(1f);
                    yield return Wait(2f);
                    break;
                case SoundAction.XpSeed:
                    if (seed == null) break;
                    yield return Fly(Ground(seed.position), 1.1f, 1.2f);
                    playSound();
                    seed.gameObject.SetActive(false);
                    yield return Wait(1.5f);
                    break;
                case SoundAction.LevelUp:
                    playSound();
                    avatar.PlayCelebrate();
                    _avatarPosed = true;
                    yield return Wait(2.5f);
                    break;
                case SoundAction.TimeUp:
                    if (cat != null) cat.SetAlert(CatAlert.TimeUp);
                    playSound();
                    avatar.PlayFail();
                    _avatarPosed = true;
                    yield return Wait(3f);
                    break;
                case SoundAction.PondSplash:
                    yield return Fly(pondSpot.position, 1.2f, 2f);
                    playSound();
                    EffectUtil.PlayAt(splash, pondSpot.position);
                    yield return Wait(0.6f);
                    ReturnBall();   // in the game the pond is out of bounds
                    yield return Wait(1.2f);
                    break;
                case SoundAction.CatSuspicious:
                    if (cat != null)
                    {
                        cat.SetAlert(CatAlert.Warning);   // Twitching, then Suspicious after a moment
                        for (var t = 0f; t < 8f && cat.State != CatState.Suspicious; t += Time.deltaTime)
                            yield return null;
                    }
                    playSound();
                    yield return Wait(2f);
                    break;
                case SoundAction.CatWake:
                    if (cat != null) cat.SetAlert(CatAlert.TimeUp);
                    playSound();
                    yield return Wait(2.5f);
                    break;
            }
            _running = null;
        }

        IEnumerator Act(PropAct act, Action playSound, float stepDistance)
        {
            _act = act;
            if (act.Mover != null)
            {
                _moverPosition = act.Mover.position;
                _moverRotation = act.Mover.rotation;
            }
            if (act.AvatarAt != null)
                avatar.TeleportTo(act.AvatarAt.position, act.AvatarAt.eulerAngles.y);
            if (act.BallFrom != null)
            {
                ball.FlyTo(act.BallFrom.position, 0f, 0.05f, 0f);
                yield return Wait(0.3f);
            }
            if (act.WalkTo != null)
            {
                yield return Walk(act.WalkTo.position, playSound, stepDistance);
                yield return Wait(0.5f);
                yield break;
            }
            if (act.BallTo != null)
                yield return Fly(act.BallTo.position, 1f, act.Apex);
            if (act.Animator != null && act.Trigger.Length > 0)
                act.Animator.SetTrigger(act.Trigger);
            if (act.SoundDelay > 0f)
                yield return Wait(act.SoundDelay);

            playSound();
            if (act.Effect != null)
            {
                if (act.EmitCount == 0) act.Effect.Clear(true);
                act.Effect.Play(true);
                if (act.EmitCount > 0) act.Effect.Emit(act.EmitCount);
            }
            if (act.BallAfter != null)
                ball.FlyTo(act.BallAfter.position, 0f, 0.9f, 2f);
            if (act.Animator != null && act.WalkSpeed > 0f)
                act.Animator.SetFloat("Speed", act.WalkSpeed);
            var spread = act.Cracks.Length > 0 ? new LakeCrackSpread(act.Cracks, Array.Empty<LineRenderer>()) : null;
            if (act.Mover != null || spread != null)
                for (var t = 0f; t < act.MoveSeconds; t += Time.deltaTime)
                {
                    var k = t / act.MoveSeconds;
                    if (act.Mover != null)
                        act.Mover.SetPositionAndRotation(_moverPosition + act.MoveBy * Mathf.SmoothStep(0f, 1f, k),
                            _moverRotation * Quaternion.Euler(act.TurnBy * Mathf.SmoothStep(0f, 1f, k)));
                    spread?.Draw(0.1f + 0.35f * k, null);
                    yield return null;
                }
            if (act.Animator != null && act.WalkSpeed > 0f)
                act.Animator.SetFloat("Speed", 0f);
            yield return Wait(act.HoldSeconds);
        }

        // Puts the last act's props back.
        void UndoAct()
        {
            if (_act == null)
                return;
            if (_act.Mover != null)
                _act.Mover.SetPositionAndRotation(_moverPosition, _moverRotation);
            if (_act.Animator != null)
            {
                _act.Animator.Rebind();
                _act.Animator.Update(0f);
            }
            foreach (var crack in _act.Cracks)
                if (crack != null) crack.enabled = false;
            _act = null;
        }

        IEnumerator Swing(SwingStyle style, Action playSound)
        {
            var club = Array.Find(clubs, c => c != null && c.Swing == style);
            if (club != null && club != avatar.CurrentTool)
            {
                avatar.SetTool(club);   // plays Equip when switching
                yield return Wait(0.9f);
            }
            avatar.PlaySwing(club);
            yield return Wait(SwingImpactDelay);
            playSound();
            EffectUtil.PlayAt(sparks, ball.Position);
            yield return Fly(landSpot.position, 1.3f, 2.5f);
            yield return Wait(1f);
        }

        IEnumerator Fly(Vector3 to, float seconds, float apex)
        {
            var landed = false;
            ball.FlyTo(to, 0f, seconds, apex, () => landed = true);
            while (!landed)
                yield return null;
        }

        // Walks there; a footstep sound every stepDistance metres, like GameplaySounds.
        IEnumerator Walk(Vector3 target, Action playSound, float stepDistance)
        {
            var arrived = false;
            avatar.WalkTo(target, () => arrived = true);
            var last = avatar.transform.position;
            var walked = 0f;
            while (!arrived)
            {
                var step = avatar.transform.position - last;
                step.y = 0f;
                last = avatar.transform.position;
                walked += step.magnitude;
                if (walked >= stepDistance)
                {
                    walked = 0f;
                    playSound();
                }
                yield return null;
            }
        }

        IEnumerator GlowUp(float seconds)
        {
            if (portalGlow == null)
                yield break;
            portalGlow.enabled = true;
            for (var t = 0f; t < seconds; t += Time.deltaTime)
            {
                portalGlow.intensity = _glowIntensity * t / seconds;
                yield return null;
            }
        }

        static WaitForSeconds Wait(float seconds) => new(seconds);

        Vector3 Ground(Vector3 point) => new(point.x, _tee.y, point.z);

        void ReturnBall()
        {
            if ((ball.Position - _tee).sqrMagnitude > 0.0001f || !ball.IsAtRest)
                ball.FlyTo(_tee, 0f, 0.05f, 0f);
        }

        void SetPortal(bool open)
        {
            foreach (var go in portalOpen)
                if (go != null) go.SetActive(open);
            foreach (var go in portalClosed)
                if (go != null) go.SetActive(!open);
            if (portalGlow != null)
            {
                portalGlow.enabled = false;
                portalGlow.intensity = 0f;
            }
        }

        // Back to the start: ball on the tee, hamster at the ball (pose cleared), cat asleep, gate closed, seed back.
        void ResetStage()
        {
            UndoAct();
            ReturnBall();
            if (_avatarPosed && _avatarAnimator != null)
            {
                _avatarAnimator.Rebind();   // Celebrate loops and Fail holds its pose: back to Idle
                _avatarAnimator.Update(0f);
            }
            _avatarPosed = false;
            avatar.TeleportTo(_tee, teeYaw);
            _stand = avatar.transform.position;
            if (cat != null)
                cat.SetAlert(CatAlert.Calm);
            SetPortal(false);
            if (seed != null)
                seed.gameObject.SetActive(true);
        }

        View CurrentView()
        {
            View fallback = null;
            foreach (var view in views)
            {
                if (view.Action == _action)
                    return view;
                if (view.Action == SoundAction.None)
                    fallback = view;
            }
            return fallback;
        }

        void LateUpdate()
        {
            var view = CurrentView();
            if (cameraTransform == null || view == null || view.Focus == null)
                return;
            var focus = view.Focus.position;
            cameraTransform.position = Vector3.SmoothDamp(cameraTransform.position, focus + view.Offset, ref _cameraVelocity, glideSeconds * 0.35f);
            var look = Quaternion.LookRotation(focus - cameraTransform.position);
            cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, look, 1f - Mathf.Exp(-8f * Time.deltaTime));
        }

        void CutToView()
        {
            var view = CurrentView();
            if (cameraTransform != null && view != null && view.Focus != null &&
                Vector3.Distance(cameraTransform.position, view.Focus.position + view.Offset) > CutDistance)
                SnapCamera();
        }

        void SnapCamera()
        {
            var view = CurrentView();
            if (cameraTransform == null || view == null || view.Focus == null)
                return;
            _cameraVelocity = Vector3.zero;
            cameraTransform.position = view.Focus.position + view.Offset;
            cameraTransform.rotation = Quaternion.LookRotation(view.Focus.position - cameraTransform.position);
        }
    }
}
