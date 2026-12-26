using System;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using UnityEngine;

namespace Project3DGP.Game.Levels.Garden
{
    /// <summary>
    /// Sir Grumblepaws, the Level 1 cat (#21). The danger timer decides the state (CatAlertMachine); this
    /// component shows it. With the rigged model (#36/#37: an Animator under "Visual") it sets the Animator int
    /// "State" (= CatState: one looping clip per state) and turns the head bone toward the ball while searching
    /// or awake. Without it, simple code poses move the placeholder's "Visual" parts. Time up = Awake = WokeUp:
    /// the level is lost (LevelManager handles the failure itself through DangerState.Failed, #27).
    ///   Asleep      lying, eyes closed, slow breathing
    ///   Twitching   lying, ears flick, tail swishes
    ///   Suspicious  lying, eyes half open, looks left and right
    ///   Searching   sits up, eyes open, follows the ball with its head
    ///   Awake       stands up, eyes wide, tail up, stares at the ball
    /// Wiring (#31): at Start the cat follows the level's danger timer (ILevelFlow.Danger, DangerManager #7):
    /// Normal / Warning / Critical / Failed -> SetAlert. The level failing (time up, GodKeys F6) also wakes it.
    /// GodKeys F2 / F3 jump the timer to Warning / Critical for testing.
    /// Search (#31): with a Walker, Searching walks around Search Centre (by the pond) within Search Radius;
    /// leaving Searching walks back to where the cat slept, and waking up (time up) stops it where it is.
    /// </summary>
    public class GardenCat : MonoBehaviour
    {
        [SerializeField] CatAlertMachine machine = new();
        [Tooltip("What the cat watches once it is suspicious (the ball).")]
        [SerializeField] Transform lookTarget;
        [Tooltip("How fast poses blend (1/s).")]
        [SerializeField] float blendSpeed = 4f;
        [Tooltip("The level's ILevelFlow (LevelManager, #27). Empty = the first one in the scene at Start.")]
        [SerializeField] MonoBehaviour flow;
        [Header("Search at Critical (#31)")]
        [Tooltip("Optional: walks the cat while Searching. TEMP(#123): the L1 stand-in until the shared NPC pathing exists.")]
        [SerializeField] CatSearchWalker walker;
        [Tooltip("Where the cat searches (by the pond, clear of the splash trap). Empty = where it sleeps.")]
        [SerializeField] Transform searchCentre;
        [Tooltip("How far around the centre it searches (m). Keep the fairway to the cup outside it.")]
        [SerializeField] float searchRadius = 3f;

        IDangerTimer _danger;
        ILevelFlow _flow;
        Vector3 _home;
        Animator _animator;          // the rigged model's, if any
        Transform _headBone;

        Transform _visual, _body, _earLeft, _earRight, _tail, _eyeLeft, _eyeRight;
        Vector3 _bodyScale, _eyeScale;
        Quaternion _earLeftRest, _earRightRest, _tailRest;

        // Current (smoothed) pose values.
        float _height, _pitch, _yaw, _eyesOpen, _tailLift;
        float _earFlickTimer;

        public CatState State => machine.State;
        public CatAlert Alert => machine.Alert;

        public event Action<CatState> StateChanged;
        /// <summary>Fires once when time is up and the cat wakes.</summary>
        public event Action WokeUp;

        void Awake()
        {
            _home = transform.position;
            _visual = transform.Find("Visual");
            _body = Part("Body");
            _earLeft = Part("EarLeft");
            _earRight = Part("EarRight");
            _tail = Part("Tail");
            _eyeLeft = Part("EyeLeft");
            _eyeRight = Part("EyeRight");
            if (_visual != null)
            {
                _animator = _visual.GetComponentInChildren<Animator>();
                if (Animated)
                    _headBone = Part("Head");
            }
            if (_body != null) _bodyScale = _body.localScale;
            if (_eyeLeft != null) _eyeScale = _eyeLeft.localScale;
            if (_earLeft != null) _earLeftRest = _earLeft.localRotation;
            if (_earRight != null) _earRightRest = _earRight.localRotation;
            if (_tail != null) _tailRest = _tail.localRotation;

            var target = TargetPose(machine.State);
            (_height, _pitch, _eyesOpen, _tailLift) = (target.Height, target.Pitch, target.EyesOpen, target.TailLift);
        }

        bool Animated => _animator != null && _animator.runtimeAnimatorController != null;

        void OnEnable()
        {
            machine.StateChanged += OnMachineStateChanged;
            if (Animated)
                _animator.SetInteger("State", (int)machine.State);
        }
        void OnDisable() => machine.StateChanged -= OnMachineStateChanged;

        // The danger timer drives the cat; no timer in the level = the cat stays as it is (SetAlert by hand).
        void Start()
        {
            _flow = LevelFlowFinder.Find(flow);
            if (_flow != null)
                _flow.LevelFailed += OnLevelFailed;
            _danger = _flow?.Danger;
            if (_danger == null)
                return;
            _danger.StateChanged += OnDangerChanged;
            OnDangerChanged(_danger.State);
        }

        void OnDestroy()
        {
            if (_danger != null)
                _danger.StateChanged -= OnDangerChanged;
            if (_flow != null)
                _flow.LevelFailed -= OnLevelFailed;
        }

        void OnLevelFailed() => SetAlert(CatAlert.TimeUp);

        // CatAlert has the same order as DangerState: Normal = Calm, Warning, Critical, Failed = TimeUp.
        void OnDangerChanged(DangerState state) => SetAlert((CatAlert)(int)state);

        public void SetAlert(CatAlert alert) => machine.SetAlert(alert);

        void OnMachineStateChanged(CatState previous, CatState next)
        {
            if (Animated)
                _animator.SetInteger("State", (int)next);
            Walk(previous, next);
            StateChanged?.Invoke(next);
            if (next == CatState.Awake)
                WokeUp?.Invoke();
        }

        void Walk(CatState previous, CatState next)
        {
            if (walker == null)
                return;
            if (next == CatState.Searching)
                walker.SearchAround(searchCentre != null ? searchCentre.position : _home, searchRadius);
            else if (next == CatState.Awake)
                walker.Stop();
            else if (previous == CatState.Searching)
                walker.WalkTo(_home);
        }

        void Update()
        {
            machine.Tick(Time.deltaTime);
            if (Animated)
                return;   // the clips pose the cat; LateUpdate adds the head turn
            if (_visual != null)
                Animate(Time.deltaTime);
        }

        // After the Animator: turn the head bone toward the ball (on top of the clip's own head motion).
        void LateUpdate()
        {
            if (!Animated || _headBone == null)
                return;
            var blend = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);
            var state = machine.State;
            var wanted = state == CatState.Searching || state == CatState.Awake ? LookYaw(state) * 0.6f : 0f;
            _yaw = Mathf.LerpAngle(_yaw, wanted, blend);
            _headBone.rotation = Quaternion.AngleAxis(_yaw, transform.up) * _headBone.rotation;
        }

        // ---- Placeholder poses ----

        readonly struct Pose
        {
            public readonly float Height, Pitch, EyesOpen, TailLift, TailSwish, Breathing;
            public Pose(float height, float pitch, float eyesOpen, float tailLift, float tailSwish, float breathing)
            {
                Height = height; Pitch = pitch; EyesOpen = eyesOpen;
                TailLift = tailLift; TailSwish = tailSwish; Breathing = breathing;
            }
        }

        // Height of the Visual (m, lying is lower), pitch (degrees, + = nose down), eye openness 0..1,
        // tail lift (degrees up), tail swish amplitude (degrees), breathing amplitude (body scale).
        static Pose TargetPose(CatState state) => state switch
        {
            CatState.Asleep => new Pose(-0.25f, 6f, 0.1f, 0f, 4f, 0.05f),
            CatState.Twitching => new Pose(-0.25f, 6f, 0.1f, 0f, 15f, 0.05f),
            CatState.Suspicious => new Pose(-0.2f, 2f, 0.5f, 10f, 10f, 0.03f),
            CatState.Searching => new Pose(0f, 0f, 1f, 20f, 30f, 0f),
            _ => new Pose(0.1f, -5f, 1.3f, 50f, 8f, 0f),   // Awake
        };

        void Animate(float dt)
        {
            var state = machine.State;
            var target = TargetPose(state);
            var blend = 1f - Mathf.Exp(-blendSpeed * dt);   // frame-rate independent smoothing
            _height = Mathf.Lerp(_height, target.Height, blend);
            _pitch = Mathf.Lerp(_pitch, target.Pitch, blend);
            _eyesOpen = Mathf.Lerp(_eyesOpen, target.EyesOpen, blend);
            _tailLift = Mathf.Lerp(_tailLift, target.TailLift, blend);
            _yaw = Mathf.LerpAngle(_yaw, LookYaw(state), blend);

            _visual.localPosition = new Vector3(0f, _height, 0f);
            _visual.localRotation = Quaternion.Euler(_pitch, _yaw, 0f);

            var time = Time.time;
            if (_body != null)
                _body.localScale = Vector3.Scale(_bodyScale, new Vector3(1f, 1f + target.Breathing * Mathf.Sin(time * 1.5f), 1f));
            if (_eyeLeft != null && _eyeRight != null)
                _eyeLeft.localScale = _eyeRight.localScale = Vector3.Scale(_eyeScale, new Vector3(1f, _eyesOpen, 1f));
            if (_tail != null)
                _tail.localRotation = _tailRest * Quaternion.Euler(-_tailLift, target.TailSwish * Mathf.Sin(time * 3f), 0f);
            AnimateEars(state, dt);
        }

        // Twitching: a quick ear flick about every 1.2 s.
        void AnimateEars(CatState state, float dt)
        {
            if (_earLeft == null || _earRight == null)
                return;
            var flick = 0f;
            if (state == CatState.Twitching)
            {
                _earFlickTimer = (_earFlickTimer + dt) % 1.2f;
                flick = _earFlickTimer < 0.15f ? 35f : 0f;
            }
            _earLeft.localRotation = _earLeftRest * Quaternion.Euler(0f, 0f, flick);
            _earRight.localRotation = _earRightRest * Quaternion.Euler(0f, 0f, -flick * 0.5f);
        }

        // Where the head points, relative to the cat's own forward (degrees).
        float LookYaw(CatState state)
        {
            switch (state)
            {
                case CatState.Suspicious:
                    return 30f * Mathf.Sin(Time.time * 0.8f);   // slow look left and right
                case CatState.Searching:
                case CatState.Awake:
                    if (lookTarget == null)
                        return 0f;
                    var local = transform.InverseTransformPoint(lookTarget.position);
                    // Atan2(x, z): angle seen from above, 0 = straight ahead. Clamp: the cat turns its head, not its body.
                    return Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -100f, 100f);
                default:
                    return 0f;
            }
        }

        Transform Part(string partName)
        {
            if (_visual == null)
                return null;
            foreach (var child in _visual.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == partName)
                    return child;
            }
            return null;
        }

        internal void SetFlowForTests(MonoBehaviour levelFlow) => flow = levelFlow;

        internal void SetSearchForTests(CatSearchWalker searchWalker, Transform centre, float radius)
        {
            walker = searchWalker;
            searchCentre = centre;
            searchRadius = radius;
        }

        [Serializable]
        internal struct Snapshot
        {
            public CatState State;
            public CatAlert Alert;
            public float Elapsed, Yaw, Pause, Radius;
            public Vector3 Position, Destination, Centre, Velocity;
            public Quaternion Rotation;
            public bool Searching, Walking;
        }

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.Cat = new Snapshot
            {
                State = State, Alert = Alert, Elapsed = machine.Elapsed, Yaw = _yaw,
                Position = transform.position, Rotation = transform.rotation
            };
            if (walker != null) walker.Capture(ref saved.Cat);
        }

        internal void Restore(Snapshot saved)
        {
            machine.Restore(saved.Alert, saved.State, saved.Elapsed);
            _yaw = saved.Yaw;
            if (Animated) _animator.SetInteger("State", (int)saved.State);
            if (walker != null) walker.Restore(saved);
            transform.SetPositionAndRotation(saved.Position, saved.Rotation);
        }
    }
}
