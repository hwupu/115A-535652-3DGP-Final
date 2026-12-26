using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Project3DGP.Core.Cameras;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Flow
{
    /// <summary>
    /// Dev cheats (#143) to reach the level ends quickly. Editor and development builds only (off in release builds).
    /// On the GameSession prefab (Magic > Game > Add God Keys), so every playable scene has them.
    ///   F1  shows / hides the helper line at the top left: which key does what.
    ///   F2  Warning now, F3 Critical now: the danger timer is fast-forwarded until it reaches that stage (for
    ///       screenshots and the cat's Critical search). Only forward: time never comes back (Retry resets it).
    ///   F5  first press, while the level has optional bonus targets not met yet (L1: the splash trap): the hamster
    ///       swings at it, the ball drops at its foot and it is met (the trap splashes and levels the hamster up to the
    ///       second club). Next press, the one-shot goal (demo): the
    ///       hamster lines up and hits a hole in one (a scripted perfect shot into the Cup), then every goal under
    ///       LevelGoals is met (the cup last) and the exit opens; he walks to the portal, the camera follows.
    ///   F6  time up: the level fails (ILevelCheats.ForceFail): its fail scene (L1: the cat wakes up), then the
    ///       time-up dialog with the defeat animation.
    ///   F7  victory: this level is recorded as finished (GameSession.RecordResult, unless it already is) and the
    ///       Ending scene loads.
    /// </summary>
    public class GodKeys : MonoBehaviour
    {
        [SerializeField] Key warningKey = Key.F2;
        [SerializeField] Key criticalKey = Key.F3;
        [SerializeField] Key goalKey = Key.F5;
        [SerializeField] Key timeUpKey = Key.F6;
        [SerializeField] Key victoryKey = Key.F7;
        [Tooltip("Shows / hides the helper line at the top left (which key does what).")]
        [SerializeField] Key helpKey = Key.F1;
        [SerializeField] bool showHelp = true;

        ILevelFlow _helpFlow;      // the level shown in the helper line; looked up again at most once a second
        float _nextHelpLookup;

        void Awake()
        {
            if (!Debug.isDebugBuild)
                enabled = false;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard[helpKey].wasPressedThisFrame)
                showHelp = !showHelp;
            if (keyboard[warningKey].wasPressedThisFrame)
                SkipTo(DangerState.Warning);
            if (keyboard[criticalKey].wasPressedThisFrame)
                SkipTo(DangerState.Critical);
            if (keyboard[goalKey].wasPressedThisFrame)
                OneShotGoal();
            if (keyboard[timeUpKey].wasPressedThisFrame)
                TimeUp();
            if (keyboard[victoryKey].wasPressedThisFrame)
                Victory();
        }

        // The helper line (dev builds only, like the keys): only in a level, at the top left. F1 hides it.
        void OnGUI()
        {
            if (!showHelp)
                return;
            if (_helpFlow == null && Time.unscaledTime >= _nextHelpLookup)
            {
                _helpFlow = LevelFlowFinder.Find(null);
                _nextHelpLookup = Time.unscaledTime + 1f;
            }
            if (_helpFlow == null || (_helpFlow as Object) == null)   // no level here, or it was unloaded
            {
                _helpFlow = null;
                return;
            }
            var text = $"God keys: {helpKey} hide   {warningKey} warning   {criticalKey} critical   " +
                       $"{goalKey} bonus / hole in one   {timeUpKey} time up   {victoryKey} victory";
            GUI.Label(new Rect(11f, 11f, 1400f, 25f), text, Shadow);   // a dark copy behind keeps it readable on grass
            GUI.Label(new Rect(10f, 10f, 1400f, 25f), text);
        }

        static GUIStyle _shadow;
        static GUIStyle Shadow => _shadow ??= new GUIStyle(GUI.skin.label) { normal = { textColor = new Color(0f, 0f, 0f, 0.8f) } };

        bool _demoRunning;
        internal enum Landing { None, Bonus, Goal }
        internal Landing PendingLanding { get; private set; }

        /// <summary>
        /// F5. First press, while the level has optional bonus targets not met yet (L1: the splash trap): the
        /// hamster lines up facing the first one and swings, the ball drops past its face to its foot, then it is met
        /// (the trap splashes and levels him up to the second club). Next press, the demo hole-in-one: he lines up
        /// facing the cup, swings, the ball flies into the cup (ShotController.TakeScriptedShot), then every goal is
        /// met and the exit opens: he walks out and the camera follows him. Without a ball at rest, a cup or a
        /// place to land by the target, the goals are met directly.
        /// </summary>
        public void OneShotGoal()
        {
            var flow = LevelFlowFinder.Find(null);
            if (flow == null || flow.Phase != LevelPhase.Playing)
            {
                Log(flow == null ? "one-shot goal: not in a level" : $"one-shot goal: the level is {flow.Phase}");
                return;
            }
            if (_demoRunning)
                return;
            if (flow.IsPaused)
                flow.SetPaused(false);
            var shot = FindAnyObjectByType<ShotController>();
            var ball = FindAnyObjectByType<GolfBall>();
            var ready = shot != null && ball != null && ball.IsAtRest && shot.Phase == ShotPhase.Aiming;

            var bonus = BonusTargets();
            if (bonus.Count > 0)
            {
                if (ready && FootOf(bonus[0].transform, ball) is { } foot)
                {
                    StartCoroutine(BonusShot(shot, ball, bonus[0], foot));
                    return;
                }
                Log($"one-shot goal: {MeetBonusTargets()} bonus target(s) met (no demo shot); press again for the hole in one");
                return;
            }

            var cup = FindCup();
            if (!ready || cup == null)
            {
                Log($"one-shot goal: no demo shot ({(cup == null ? "no Cup in the level" : "no ball at rest")}); meeting the goals directly");
                MeetAllGoals();
                return;
            }
            // The ball sinks into the hole: its centre a radius below the cup's ground.
            StartCoroutine(DemoShot(shot, ball, cup.position, cup.position + Vector3.down * BallRadius(ball), () =>
            {
                MeetAllGoals();
                var orbit = FindAnyObjectByType<OrbitFollowCamera>();
                var avatar = FindAnyObjectByType<GolferAvatar>();
                if (orbit != null && avatar != null)
                    orbit.Target = avatar.transform;   // watch the walk to the portal (CameraRig does this itself)
            }, "hole in one!"));
        }

        // Saved demo arcs have no serializable coroutine callback. Rebind the same landing action.
        internal void ResumeDemo(GolfBall ball, Landing landing)
        {
            if (Debug.isDebugBuild && landing != Landing.None)
                StartCoroutine(FinishResumedShot(ball, landing));
        }

        IEnumerator FinishResumedShot(GolfBall ball, Landing landing)
        {
            PendingLanding = landing;
            _demoRunning = true;
            while (ball != null && !ball.IsAtRest) yield return null;
            yield return new WaitForSeconds(0.4f);
            PendingLanding = Landing.None;
            _demoRunning = false;
            if (ball == null) yield break;
            if (landing == Landing.Bonus) MeetBonusTargets();
            else MeetAllGoals();
        }

        IEnumerator BonusShot(ShotController shot, GolfBall ball, LevelGoal target, Vector3 foot)
        {
            var inputWas = shot.InputEnabled;
            yield return DemoShot(shot, ball, AimPoint(target.transform), foot, () =>
            {
                MeetBonusTargets();
                Log("one-shot goal: bonus target hit; press again for the hole in one");
            }, $"shot at the bonus target {target.name}");
            if (shot != null)
                shot.InputEnabled = inputWas;
        }

        // The scripted shot: the hamster stands at the ball facing lookAt and swings; the ball flies to landAt; then
        // done runs (unless the scene was reloaded meanwhile).
        IEnumerator DemoShot(ShotController shot, GolfBall ball, Vector3 lookAt, Vector3 landAt, System.Action done, string what)
        {
            _demoRunning = true;
            shot.InputEnabled = false;   // the player can't shoot; the avatar keeps the facing below
            var toTarget = lookAt - ball.Position;
            var yaw = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
            var avatar = FindAnyObjectByType<GolferAvatar>();
            if (avatar != null)
            {
                avatar.TeleportTo(ball.Position, yaw);   // stance beside the ball, facing the target
                yield return new WaitForSeconds(0.6f);
                if (ball == null)
                {
                    _demoRunning = false;
                    yield break;
                }
            }
            var landed = false;
            if (!shot.TakeScriptedShot(landAt, SwingImpactDelay, () => landed = true))
            {
                _demoRunning = false;
                done();
                yield break;
            }
            PendingLanding = BonusTargets().Count > 0 ? Landing.Bonus : Landing.Goal;
            Log("one-shot goal: " + what);
            while (!landed)
            {
                if (ball == null)   // the scene was reloaded (Retry)
                {
                    PendingLanding = Landing.None;
                    _demoRunning = false;
                    yield break;
                }
                yield return null;
            }
            yield return new WaitForSeconds(0.4f);
            PendingLanding = Landing.None;
            if (ball != null)
                done();
            _demoRunning = false;
        }

        // Swing_Club hits on frame 10 at 24 fps; the ball leaves then.
        const float SwingImpactDelay = 0.4f;

        static float BallRadius(GolfBall ball) =>
            ball.TryGetComponent(out SphereCollider sphere) ? sphere.bounds.extents.y : 0.05f;

        // Where the ball lands for a bonus target: on the ground just in front of it, on the ball's side, so the arc
        // drops past its face (the L1 trap stands at the pond edge: a little further out if that spot is water).
        // Null if there is no solid ground within 4 m.
        static Vector3? FootOf(Transform target, GolfBall ball)
        {
            var aim = AimPoint(target);
            var toBall = ball.Position - aim;
            toBall.y = 0f;
            var side = toBall.sqrMagnitude > 0.001f ? toBall.normalized : Vector3.back;
            for (var step = 0.8f; step <= 4f; step += 0.8f)
                if (GroundAt(aim + side * step, target) is { } ground)
                    return ground + Vector3.up * BallRadius(ball);
            return null;
        }

        // The target's hit box (its first solid collider, wherever it was moved), else its position.
        static Vector3 AimPoint(Transform target)
        {
            var box = target.GetComponentsInChildren<Collider>().FirstOrDefault(c => !c.isTrigger && c.enabled);
            return box != null ? box.bounds.center : target.position;
        }

        static Vector3? GroundAt(Vector3 point, Transform ignore)
        {
            var hits = Physics.RaycastAll(point + Vector3.up * 3f, Vector3.down, 10f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            foreach (var hit in hits.OrderBy(h => h.distance))
            {
                if (hit.collider.GetComponentInParent<InvalidZone>() != null)
                    return null;   // water (or another invalid zone) before the ground
                if (hit.collider.isTrigger || hit.collider.GetComponentInParent<GolfBall>() != null || hit.collider.transform.IsChildOf(ignore))
                    continue;
                return hit.point;
            }
            return null;
        }

        // The cup: a LevelGoal named like it (Cup, #18) or, before that exists, the Cup prefab instance by name.
        static Transform FindCup()
        {
            var goal = FindObjectsByType<LevelGoal>(FindObjectsSortMode.None).FirstOrDefault(g => g.GetType().Name.Contains("Cup") || g.name.StartsWith("Cup"));
            if (goal != null)
                return goal.transform;
            return FindObjectsByType<Transform>(FindObjectsSortMode.None).FirstOrDefault(t => t.name == "Cup" || t.name.StartsWith("Cup ("));
        }

        /// <summary>
        /// F5, first press: meets the optional bonus targets not met yet (goals outside LevelGoals, when the level has
        /// a LevelGoals group; L1: the splash trap and its second-club level-up). Returns how many.
        /// </summary>
        public static int MeetBonusTargets()
        {
            var bonus = BonusTargets();
            foreach (var target in bonus)
                target.ForceMet();
            return bonus.Count;
        }

        // Goals outside LevelGoals not met yet, when the level has a LevelGoals group (else every goal is a level goal).
        static List<LevelGoal> BonusTargets()
        {
            var all = FindObjectsByType<LevelGoal>(FindObjectsSortMode.None);
            if (!all.Any(g => g.GetComponentInParent<LevelGoals>(true) != null))
                return new List<LevelGoal>();
            return all.Where(g => !g.IsMet && g.GetComponentInParent<LevelGoals>(true) == null).OrderBy(g => g.name).ToList();
        }

        public static void MeetAllGoals()
        {
            var flow = LevelFlowFinder.Find(null);
            if (flow == null || flow.Phase != LevelPhase.Playing)
            {
                Log(flow == null ? "one-shot goal: not in a level" : $"one-shot goal: the level is {flow.Phase}");
                return;
            }
            if (flow.IsPaused)
                flow.SetPaused(false);
            // Only the level's goals (under LevelGoals, #18) when it has them: optional bonus targets such as the L1
            // splash trap are left alone. Goals that are not accepting yet (the cup, until the others are met) go last.
            var all = FindObjectsByType<LevelGoal>(FindObjectsSortMode.None);
            var grouped = all.Where(g => g.GetComponentInParent<LevelGoals>(true) != null).ToArray();
            var goals = (grouped.Length > 0 ? grouped : all).OrderBy(g => g.Accepting ? 0 : 1).ToList();
            foreach (var goal in goals)
                goal.ForceMet();
            var exit = FindAnyObjectByType<LevelExit>();
            if (exit != null && !exit.IsOpen)
                exit.Open();   // until LevelGoals (#18) opens it when all goals are met
            Log($"one-shot goal: {goals.Count} goal(s) met{(exit != null ? ", exit open" : ", no exit in this level")}");
        }

        /// <summary>
        /// F2 / F3: fast-forwards the level's danger timer (DangerManager) in 1 s steps until it reaches the stage
        /// (never into Failed). Ignored while the ball flies or the timer is paused, or once the stage is reached.
        /// </summary>
        public static void SkipTo(DangerState stage)
        {
            var flow = LevelFlowFinder.Find(null);
            if (flow == null || flow.Phase != LevelPhase.Playing || flow.Danger is not DangerManager danger)
            {
                Log($"skip to {stage}: no running danger timer in this level");
                return;
            }
            if (flow.IsPaused)
                flow.SetPaused(false);
            var skipped = 0;
            while (danger.IsRunning && danger.State < stage && danger.RemainingSeconds > 1f)
            {
                danger.Tick(1f);
                skipped++;
            }
            Log($"skip to {stage}: {skipped} s skipped, {danger.RemainingSeconds:0} s left ({danger.State})");
        }

        public static void TimeUp()
        {
            var flow = LevelFlowFinder.Find(null);
            if (flow == null || flow.Phase != LevelPhase.Playing)
            {
                Log(flow == null ? "time up: not in a level" : $"time up: the level is {flow.Phase}");
                return;
            }
            if (flow is not ILevelCheats cheats)
            {
                Log($"time up: {flow.GetType().Name} does not implement ILevelCheats");
                return;
            }
            if (flow.IsPaused)
                flow.SetPaused(false);
            cheats.ForceFail();
            Log("time up");
        }

        public static void Victory()
        {
            var level = SceneManager.GetActiveScene().name;
            var session = GameSession.Instance;
            if (session != null && level != GameScenes.MainMenu && level != GameScenes.Ending
                && session.Data.RunResults.All(r => r.LevelId != level))
            {
                var flow = LevelFlowFinder.Find(null);
                var strokes = flow?.Strokes?.Strokes ?? 0;
                var remaining = flow?.Danger?.RemainingSeconds ?? 0f;
                session.RecordResult(new LevelResult(level, strokes, remaining, 0));
            }
            Time.timeScale = 1f;
            Log($"victory: {level} -> {GameScenes.Ending}");
            SceneManager.LoadScene(GameScenes.Ending);
        }

        static void Log(string message) => Debug.Log("[GodKeys] " + message);
    }
}
