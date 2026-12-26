using System;
using System.Collections.Generic;
using System.Linq;
using Project3DGP.Core.Cameras;
using Project3DGP.Core.Environment;
using Project3DGP.Core.Movement;
using Project3DGP.Core.UI;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Scoring;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Session
{
    /// <summary>Format 1. Values only, no scene object references or Unity instance IDs.</summary>
    [Serializable]
    internal sealed class LevelSnapshot
    {
        public string Course, Club;
        public float Seconds, MarkerPhase, MapSize;
        public int Strokes, ExploreView;
        public bool ShotInFlight, TimerSuspended, FinalRestPending, Armed;
        public PlayerMode Mode;
        public Vector3 PlayerPosition;
        public Quaternion PlayerRotation;
        public ActorAnimation PlayerAnimation, CatAnimation, GuardAnimation;
        public CharacterWalker.Motion Motion;
        public GolfBall.Snapshot Ball;
        public GodKeys.Landing DemoLanding;
        public CameraRig.Snapshot Camera;
        public string[] Goals, Pickups;
        public DialogBar.Line[] Hints;
        public bool ShotHint, GoalHint, WarningHint, CriticalHint;
        public GardenCat.Snapshot Cat;
        public GuardSnapshot Guard;
        public Quaternion KeyRotation;
        public Vector3 KeyPosition;
        public bool KeyCollected, DoorOpening, DoorOpen;
        public float DoorTime, StormTime, StormStrength, WeatherTime;
        public DriftRespawner.Snapshot[] Drifts;
        public float CrackProgress, WarningSeconds;
        public int SnowCatches, CaughtSurface, LaunchSurface;
        public UnityEngine.Random.State RandomState;

        public static LevelSnapshot Capture(LevelManager level)
        {
            var scene = level.gameObject.scene;
            var modes = level.Modes;
            var avatar = level.Avatar;
            var saved = new LevelSnapshot
            {
                Course = scene.name, Seconds = level.Danger.RemainingSeconds, Strokes = level.Score.Strokes,
                TimerSuspended = level.DangerManager.InFlight, FinalRestPending = level.FinalRestPending,
                Ball = level.Ball.Capture(), Club = level.Shot.CurrentClub.name,
                MarkerPhase = level.Shot.MarkerPhase, ShotInFlight = level.Shot.Phase == ShotPhase.InFlight,
                Mode = modes.Mode, Armed = modes.Armed, ExploreView = modes.ExploreView,
                PlayerPosition = avatar.transform.position, PlayerRotation = avatar.transform.rotation,
                Motion = avatar.GetComponent<CharacterWalker>().CaptureMotion(),
                Camera = level.CameraRig.Capture(),
                MapSize = Find<MinimapCamera>(scene).GetComponent<Camera>().orthographicSize,
                Hints = Find<DialogBar>(scene).CaptureLines(),
                Goals = All<LevelGoal>(scene).Where(g => g.IsMet).Select(Key).ToArray(),
                Pickups = All<XpCollectible>(scene).Where(p => p.IsCollected).Select(Key).ToArray(),
                RandomState = UnityEngine.Random.state
            };
            saved.DemoLanding = GameSession.Instance?.GetComponent<GodKeys>()?.PendingLanding ?? GodKeys.Landing.None;
            Find<GardenTutorial>(scene)?.Capture(saved);
            saved.PlayerAnimation = ActorAnimation.Capture(avatar);
            var cat = Find<GardenCat>(scene);
            cat?.Capture(saved);
            saved.CatAnimation = ActorAnimation.Capture(cat);
            saved.GuardAnimation = ActorAnimation.Capture((Component)Find<DesertGolem>(scene) ?? Find<LakeIceGolem>(scene));
            Find<DesertKey>(scene)?.Capture(saved);
            Find<DesertDoor>(scene)?.Capture(saved);
            Find<DesertSandstorm>(scene)?.Capture(saved);
            Find<DesertGolem>(scene)?.Capture(saved);
            saved.Drifts = All<DriftRespawner>(scene).OrderBy(Key).Select(d => d.Capture()).ToArray();
            Find<LakeIceGolem>(scene)?.Capture(saved);
            Find<LakeIceDanger>(scene)?.Capture(saved);
            Find<LakeBallSnow>(scene)?.Capture(saved);
            return saved;
        }

        public void Restore(LevelManager level, PlayerModeController modes)
        {
            var scene = level.gameObject.scene;
            level.Score.RestoreStrokes(Strokes);
            level.DangerManager.RestoreAttempt(Seconds, TimerSuspended);
            level.Ball.Restore(Ball);
            GameSession.Instance?.GetComponent<GodKeys>()?.ResumeDemo(level.Ball, DemoLanding);
            level.Shot.RestoreShot(Club, MarkerPhase, ShotInFlight);

            // Set all flags first. The east switch depends on both the lever and the guardian.
            foreach (var goal in All<LevelGoal>(scene))
                if (Array.IndexOf(Goals, Key(goal)) >= 0) goal.RestoreMet();
            foreach (var target in All<BallHitTarget>(scene)) target.RestoreVisual();
            Find<LakeRescuePuzzle>(scene)?.RefreshEastSwitch();
            level.Goals.RefreshAfterLoad();
            foreach (var seed in All<XpCollectible>(scene))
                if (Array.IndexOf(Pickups, Key(seed)) >= 0) seed.RestoreCollected();

            Find<DesertKey>(scene)?.Restore(this);
            Find<DesertDoor>(scene)?.Restore(this);
            Find<DesertSandstorm>(scene)?.Restore(this);
            var drifts = All<DriftRespawner>(scene).OrderBy(Key).ToArray();
            for (int i = 0; i < Mathf.Min(drifts.Length, Drifts.Length); i++)
                drifts[i].Restore(Drifts[i]);
            Find<LakeIceDanger>(scene)?.RestoreAttempt(this);
            Find<LakeBallSnow>(scene)?.Restore(this);

            var avatar = level.Avatar;
            var walker = avatar.GetComponent<CharacterWalker>();
            walker.enabled = false;
            if (Mode == PlayerMode.Shooting) avatar.TeleportTo(Ball.Position, Camera.Yaw);
            avatar.transform.SetPositionAndRotation(PlayerPosition, PlayerRotation);
            modes.RestoreMode(Mode, Armed, ExploreView);
            walker.RestoreMotion(Motion);
            level.CameraRig.Restore(Camera);
            Find<MinimapCamera>(scene).GetComponent<Camera>().orthographicSize = MapSize;
            Physics.SyncTransforms();

            Find<GardenCat>(scene)?.Restore(Cat);
            Find<DesertGolem>(scene)?.Restore(Guard);
            Find<LakeIceGolem>(scene)?.Restore(Guard);
            PlayerAnimation.Restore(avatar);
            CatAnimation.Restore(Find<GardenCat>(scene));
            GuardAnimation.Restore((Component)Find<DesertGolem>(scene) ?? Find<LakeIceGolem>(scene));
            Find<GardenTutorial>(scene)?.Restore(this);
            Find<DialogBar>(scene).RestoreLines(Hints);
            UnityEngine.Random.state = RandomState;
        }

        // Search only this authored course, including deactivated pickups. Multiple components
        // can share a transform (the lake lever is also the rescue puzzle).
        static IEnumerable<T> All<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

        static T Find<T>(Scene scene) where T : Component => All<T>(scene).FirstOrDefault();

        static string Key(Component item)
        {
            var key = item.GetType().Name;
            for (var t = item.transform; t != null; t = t.parent)
            {
                // Ignore unrelated siblings (including the discarded GameSession instance).
                int occurrence = 0;
                if (t.parent != null)
                    for (int i = 0; i < t.GetSiblingIndex(); i++)
                        if (t.parent.GetChild(i).name == t.name) occurrence++;
                key = t.name + "[" + occurrence + "]/" + key;
            }
            return key;
        }

        public bool IsValid(string course, GameSessionData session) =>
            Course == course && !string.IsNullOrEmpty(Club) && session?.UnlockedClubs?.Contains(Club) == true
            && Seconds >= 0f && float.IsFinite(Seconds) && Strokes >= 0 && MarkerPhase >= 0f && float.IsFinite(MarkerPhase)
            && Mode is PlayerMode.Walking or PlayerMode.Shooting or PlayerMode.BallInFlight
            && Enum.IsDefined(typeof(CameraView), Camera.View) && MapSize > 0f && float.IsFinite(MapSize)
            && Finite(PlayerPosition) && Rotation(PlayerRotation) && Finite(Motion.Velocity)
            && Finite(Camera.Position) && Rotation(Camera.Rotation) && Finite(Camera.FlyPosition)
            && float.IsFinite(Camera.Yaw) && float.IsFinite(Camera.Pitch)
            && Finite(Ball.Position) && Rotation(Ball.Rotation) && Finite(Ball.LastRest)
            && Finite(Ball.Velocity) && Finite(Ball.Spin) && Ball.Ground != null && Ball.Ground.Length <= 10
            && Ball.Ground.All(Finite) && Ball.Total >= 0f && Ball.Still >= 0f
            && Ball.Arc.Duration >= 0f && float.IsFinite(Ball.Arc.Duration)
            && Finite(Ball.Arc.From) && Finite(Ball.Arc.To) && float.IsFinite(Ball.Arc.Apex)
            && Ball.Arc.Elapsed >= 0f && Ball.Arc.Elapsed <= Ball.Arc.Duration && Ball.Arc.Delay >= 0f
            && Enum.IsDefined(typeof(GodKeys.Landing), DemoLanding)
            && (!ShotInFlight || !Ball.AtRest) && (Seconds > 0f || TimerSuspended || FinalRestPending)
            && Goals != null && Pickups != null && Drifts != null && Hints != null
            && Goals.All(g => !string.IsNullOrEmpty(g) && !g.EndsWith("/Cup", StringComparison.Ordinal))
            && CrackProgress >= 0f && CrackProgress <= 1f && WarningSeconds >= 0f
            && StormStrength >= 0f && StormStrength <= 1f && DoorTime >= 0f
            && (course == "L3_Lake" || (Rotation(Cat.Rotation) && Finite(Cat.Position) && Finite(Cat.Destination)
                && Finite(Cat.Velocity) && Enum.IsDefined(typeof(CatState), Cat.State)))
            && (course != "L2_Desert" || (Rotation(KeyRotation) && Finite(KeyPosition)
                && Drifts.All(d => d.Bodies != null && d.Bodies.All(b => Finite(b.Position)
                    && Rotation(b.Rotation) && Finite(b.Velocity) && Finite(b.Spin)))))
            && (course == GameScenes.FirstLevel || Guard.Valid(course == "L3_Lake"));

        internal static bool Finite(Vector3 v) => float.IsFinite(v.sqrMagnitude);
        internal static bool Rotation(Quaternion q) => Mathf.Abs(Quaternion.Dot(q, q) - 1f) < 0.01f;
    }

    [Serializable]
    internal struct ActorAnimation
    {
        public int State;
        public float Time;

        public static ActorAnimation Capture(Component actor)
        {
            var animator = actor != null ? actor.GetComponentInChildren<Animator>() : null;
            if (animator == null || !animator.isInitialized) return default;
            var clip = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);
            return new ActorAnimation { State = clip.fullPathHash, Time = clip.normalizedTime };
        }

        public void Restore(Component actor)
        {
            if (actor == null || State == 0 || !float.IsFinite(Time)) return;
            var animator = actor.GetComponentInChildren<Animator>();
            if (animator == null || !animator.isInitialized || !animator.HasState(0, State)) return;
            animator.Play(State, 0, Time);
        }
    }

    [Serializable]
    internal struct GuardSnapshot
    {
        public Vector3 Position, Velocity, Destination;
        public Quaternion Rotation;
        public int State;
        public bool ToA, Kicked, Moving;
        public float Elapsed, Cooldown;

        public static GuardSnapshot Capture(NavMeshAgent agent, int state, bool toA, float elapsed, float until)
        {
            bool moving = agent.isOnNavMesh && !agent.isStopped && (agent.hasPath || agent.pathPending);
            return new GuardSnapshot
            {
                State = state, ToA = toA, Elapsed = elapsed, Cooldown = Mathf.Max(0f, until - Time.time),
                Position = agent.transform.position, Rotation = agent.transform.rotation,
                Velocity = agent.velocity, Moving = moving,
                Destination = moving && LevelSnapshot.Finite(agent.destination) ? agent.destination : agent.transform.position
            };
        }

        public void Restore(NavMeshAgent agent)
        {
            if (agent.isOnNavMesh && agent.Warp(Position))
            {
                agent.isStopped = !Moving;
                agent.updateRotation = Moving;
                if (Moving) agent.SetDestination(Destination);
                agent.velocity = Velocity;
            }
            agent.transform.SetPositionAndRotation(Position, Rotation);
        }

        public bool Valid(bool lake) => State >= 0 && State <= (lake ? (int)IceGolemState.Distracted : (int)GolemState.Recover)
            && Elapsed >= 0 && Cooldown >= 0 && LevelSnapshot.Finite(Position) && LevelSnapshot.Rotation(Rotation)
            && LevelSnapshot.Finite(Velocity) && LevelSnapshot.Finite(Destination);
    }
}
