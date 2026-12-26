using System;
using System.Collections;
using System.Linq;
using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Desert;
using Project3DGP.Game.Levels.Garden;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Showcase
{
    /// <summary>
    /// Recording scene for the trailer slide (#160): the game plays itself. Press Play and record.
    /// Main menu -> L1 -> L2 -> L3 -> Ending, in the real level scenes with the real systems (LevelManager, shots,
    /// danger timer, cat, golems, goals, portals). This object survives the scene loads and acts as the player:
    ///   walking   GolfInput.ScriptedMove instead of WASD (so wind, ice and the hot plate still push the hamster)
    ///   shots     ShotController.TakeScriptedShot, the god-key shot: always lands on the planned spot
    ///   targets   a scripted flight has no collisions, so levers and bonus targets are met when the ball lands
    ///   danger    GodKeys.SkipTo fast-forwards to Warning and Critical
    ///   cuts      the hamster is moved close to the ball between shots; Close-ups move the camera after CameraRig
    ///   1 / 2 / 3 / 4   start at L1 / L2 / L3 / Ending      0   from the main menu
    ///   U               show / hide the game's HUD          H   show / hide the title cards and the help line
    /// Nothing is saved: only the pause menu writes the save file.
    /// Built by Magic > Showcase > Build Autoplay Scene.
    /// </summary>
    [DefaultExecutionOrder(1000)]   // LateUpdate after CameraRig, so a close-up wins
    public class AutoplayShowcase : MonoBehaviour
    {
        [Tooltip("The shared input asset (Settings/Input/GolfInput).")]
        [SerializeField] GolfInput input;
        [Tooltip("Seconds on the main menu before L1.")]
        [SerializeField] float menuSeconds = 3.5f;
        [Tooltip("Seconds on the Ending: the rescue (7.8 s), then the results.")]
        [SerializeField] float endingSeconds = 13f;
        [Tooltip("The game's HUD (time, strokes, clubs, minimap). U switches it while playing.")]
        [SerializeField] bool showHud = true;
        [Tooltip("Level name cards. H switches them while playing.")]
        [SerializeField] bool showText = true;

        [Header("Where the ball lands (world x, z; the height comes from the ground)")]
        [SerializeField] Vector2 gardenFairway = new(-17.5f, 9f);
        [SerializeField] Vector2 desertWind = new(-21.5f, 11.5f);
        [SerializeField] Vector2 desertGate = new(-44f, 13f);
        [SerializeField] Vector2 desertArena = new(-44f, 45f);

        LevelManager _level;
        PlayerModeController _modes;
        CharacterWalker _walker;
        Camera _camera;
        Coroutine _run;
        string _card;
        float _cardUntil, _helpUntil;

        // The running close-up: the camera moves from one offset to the other around a (moving) focus.
        Func<Vector3> _focus;
        Vector3 _offsetFrom, _offsetTo;
        float _shotStart, _shotSeconds;
        bool _avoidWalls;

        const float MaxCloseUp = 18f;   // overviews look over everything; closer cameras must not end up in a wall

        internal bool Finished { get; private set; }
        /// <summary>How often the plan failed and the autoplay had to help itself (see the Console).</summary>
        internal int Fallbacks { get; private set; }
        internal string Beat { get; private set; } = "";

        void Awake() => DontDestroyOnLoad(gameObject);

        void Start()
        {
            _helpUntil = Time.time + menuSeconds;
            Restart(0);
        }

        void OnDestroy()
        {
            if (input != null)
                input.ScriptedMove = null;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.digit0Key.wasPressedThisFrame) Restart(0);
            if (keyboard.digit1Key.wasPressedThisFrame) Restart(1);
            if (keyboard.digit2Key.wasPressedThisFrame) Restart(2);
            if (keyboard.digit3Key.wasPressedThisFrame) Restart(3);
            if (keyboard.digit4Key.wasPressedThisFrame) Restart(4);
            if (keyboard.hKey.wasPressedThisFrame) showText = !showText;
            if (keyboard.uKey.wasPressedThisFrame)
            {
                showHud = !showHud;
                ApplyHud();
            }
        }

        void Restart(int from)
        {
            if (_run != null)
                StopAllCoroutines();
            input.ScriptedMove = null;
            _focus = null;
            Time.timeScale = 1f;
            Finished = false;
            Fallbacks = 0;
            var session = GameSession.Instance;
            if (session != null)
            {
                var fresh = session.NewGame();
                fresh.Settings = session.Data.Settings;   // keep the volumes
                session.Load(fresh);
            }
            _run = StartCoroutine(Run(from));
        }

        IEnumerator Run(int from)
        {
            if (from == 0)
            {
                Note("main menu");
                SceneManager.LoadScene(GameScenes.MainMenu);
                yield return new WaitForSeconds(menuSeconds);
            }
            if (from <= 1)
            {
                SceneManager.LoadScene("L1_Garden");
                yield return EnterLevel("L1_Garden", "Level 1   ·   Sunny Garden");
                yield return Garden();
            }
            if (from <= 2)
            {
                if (from == 2) SceneManager.LoadScene("L2_Desert");
                yield return EnterLevel("L2_Desert", "Level 2   ·   Windy Desert");
                yield return Desert();
            }
            if (from <= 3)
            {
                if (from == 3) SceneManager.LoadScene("L3_Lake");
                yield return EnterLevel("L3_Lake", "Level 3   ·   Frozen Lake");
                yield return Lake();
            }
            if (from == 4) SceneManager.LoadScene(GameScenes.Ending);
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == GameScenes.Ending, 5f, "the Ending to load");
            Note("ending");
            yield return new WaitForSeconds(endingSeconds);
            Finished = true;
            _helpUntil = float.PositiveInfinity;
        }

        // ---- The three levels ----

        IEnumerator Garden()
        {
            yield return CloseUp("L1 overview", () => new Vector3(-6f, 0f, -2f), new Vector3(-24f, 17f, -30f), new Vector3(-15f, 8f, -25f), 4f);
            yield return Approach(5f, awayFrom: OnGround(gardenFairway));
            yield return Shoot("L1 tee shot", OnGround(gardenFairway));

            var trap = FindAnyObjectByType<GardenSplashTrap>().GetComponent<BallHitTarget>();
            yield return Approach(6f);
            yield return Shoot("L1 splash trap", InFrontOf(trap.transform, 0.9f));
            trap.ForceMet();   // splash, level up, second club
            yield return CloseUp("L1 splash", () => trap.transform.position, new Vector3(-4f, 1.6f, -4f), new Vector3(-3f, 1.2f, -5f), 2.5f);

            var cat = FindAnyObjectByType<GardenCat>().transform;
            GodKeys.SkipTo(DangerState.Warning);
            yield return CloseUp("L1 cat stirs", () => cat.position + Vector3.up * 0.7f, new Vector3(-2.6f, 1.2f, -3.4f), new Vector3(-1.6f, 0.7f, -2.8f), 3f);
            GodKeys.SkipTo(DangerState.Critical);
            yield return CloseUp("L1 cat searches", () => cat.position + Vector3.up * 0.7f, new Vector3(-2.5f, 1.4f, -4f), new Vector3(1.5f, 1.2f, -4f), 4f);

            yield return Approach(4f);
            yield return Win("L1 hole in one");
        }

        IEnumerator Desert()
        {
            yield return CloseUp("L2 overview", () => new Vector3(-24f, 2f, 28f), new Vector3(34f, 24f, -34f), new Vector3(24f, 14f, -30f), 4f);
            yield return Approach(5f, awayFrom: OnGround(desertWind));
            yield return Shoot("L2 through the wind", OnGround(desertWind));
            yield return Approach(7f);
            yield return Shoot("L2 to the gate", OnGround(desertGate));

            // The hot plate throws the hamster up to the key, which opens the gate.
            var key = FindAnyObjectByType<DesertKey>();
            var plate = FindAnyObjectByType<Core.Environment.HotPlateZone>().transform.position;
            var door = FindAnyObjectByType<DesertDoor>().transform.position;
            var hamster = _level.Avatar.transform;
            PlaceHamster(plate + new Vector3(0f, 0f, 4f), plate);
            StartCloseUp("L2 hot plate and key", () => hamster.position + Vector3.up * 0.8f, new Vector3(6f, 1.2f, 3f), new Vector3(6f, 0.6f, -2f), 5f);
            for (var t = 0f; t < 6f && !key.IsCollected; t += Time.deltaTime)
            {
                // On the ground: to the plate. In the air: under the key.
                var target = hamster.position.y > 0.6f ? key.transform.position : plate;
                Steer(target - hamster.position);
                yield return null;
            }
            input.ScriptedMove = null;
            if (!key.IsCollected)
            {
                Help("the hamster missed the key");
                key.Collect();
            }
            yield return new WaitForSeconds(0.4f);
            yield return CloseUp("L2 gate opens", () => door + Vector3.up * 1.8f, new Vector3(3f, 0.6f, -9f), new Vector3(1f, 0.4f, -7f), 2.6f);

            yield return Approach(4f);
            // Close to the golem, wherever his patrol has taken him: he only notices a ball within 8 m.
            var golem = FindAnyObjectByType<DesertGolem>();
            var guard = new Vector2(golem.transform.position.x, golem.transform.position.z);
            yield return Shoot("L2 into the arena", OnGround(Vector2.MoveTowards(guard, desertArena, 4f)));
            StartCloseUp("L2 golem", () => golem.transform.position + Vector3.up * 1.2f,
                new Vector3(5.5f, 2f, -5.5f), new Vector3(5f, 1.6f, -5f), 14f);
            yield return WaitUntil(() => golem.State == GolemState.Recover, 14f, "the golem's kick");
            GodKeys.SkipTo(DangerState.Critical);   // the storm needs a few seconds to build up
            yield return new WaitForSeconds(1f);
            yield return CloseUp("L2 sandstorm", () => golem.transform.position + Vector3.up * 1.5f, new Vector3(5f, 2.5f, -9f), new Vector3(8f, 5f, -14f), 4.5f);
            yield return WaitUntil(() => _level.Ball.IsAtRest, 20f, "the kicked ball to stop");

            yield return Approach(5f);
            yield return Win("L2 hole in one");
        }

        IEnumerator Lake()
        {
            var puzzle = FindAnyObjectByType<LakeRescuePuzzle>();
            var lever = puzzle.GetComponent<BallHitTarget>();
            var east = _level.Goals.GetComponentsInChildren<BallHitTarget>().First(target => target != lever);
            var golem = FindAnyObjectByType<LakeIceGolem>().transform;

            yield return CloseUp("L3 overview", () => new Vector3(0f, 2f, 30f), new Vector3(-20f, 20f, -44f), new Vector3(-8f, 10f, -38f), 4f);
            yield return Approach(6f, awayFrom: lever.transform.position);
            yield return Shoot("L3 first lever", InFrontOf(lever.transform, 0.7f));
            lever.ForceMet();   // the golem turns away
            yield return CloseUp("L3 golem turns away", () => golem.position + Vector3.up * 1.4f, new Vector3(-4.5f, 1.4f, -5f), new Vector3(-3f, 0.8f, -4.5f), 3f);
            if (!puzzle.IsMet)
            {
                Help("the ice golem has not turned away");
                puzzle.ForceMet();
            }

            GodKeys.SkipTo(DangerState.Warning);
            yield return CloseUp("L3 ice cracks", () => new Vector3(0f, 0f, 14f), new Vector3(-6f, 5f, -11f), new Vector3(-2f, 3f, -9f), 3f);
            yield return Approach(7f);
            yield return Shoot("L3 east lever", InFrontOf(east.transform, 0.8f));
            east.ForceMet();
            yield return new WaitForSeconds(0.6f);
            GodKeys.SkipTo(DangerState.Critical);
            yield return CloseUp("L3 critical", () => _level.Ball.Position, new Vector3(-6f, 6f, -7f), new Vector3(-3f, 3f, -5f), 3f);
            yield return Approach(5f);
            yield return Win("L3 last putt");
        }

        // ---- Beats ----

        IEnumerator EnterLevel(string scene, string card)
        {
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == scene, 6f, scene + " to load");
            yield return null;
            _level = FindAnyObjectByType<LevelManager>();
            yield return WaitUntil(() => _level.Phase == LevelPhase.Playing, 3f, scene + " to start");
            yield return null;   // PlayerModeController starts one frame later
            _modes = FindAnyObjectByType<PlayerModeController>();
            _walker = _level.Avatar.GetComponent<CharacterWalker>();
            _camera = Camera.main;
            foreach (var keys in FindObjectsByType<GodKeys>(FindObjectsSortMode.None))
                keys.enabled = false;        // no helper line in the video; the static cheats still work
            foreach (var tutorial in FindObjectsByType<GardenTutorial>(FindObjectsSortMode.None))
                Destroy(tutorial);           // no "click now" hints: nobody clicks
            foreach (var hints in FindObjectsByType<Core.UI.DialogBar>(FindObjectsSortMode.None))
                hints.Clear();               // the ones it has already shown
            ApplyHud();
            _card = card;
            _cardUntil = Time.time + 3.5f;
        }

        void ApplyHud()
        {
            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
                if (canvas.isRootCanvas && canvas.name == "HUD")
                    canvas.enabled = showHud;
        }

        /// <summary>
        /// Cuts to the hamster a few metres from the ball, then walks up to it until the shot starts
        /// (PlayerModeController: Walking -> Shooting).
        /// </summary>
        IEnumerator Approach(float distance, Vector3? awayFrom = null)
        {
            var ball = _level.Ball.Position;
            yield return WaitUntil(() => _modes.Mode == PlayerMode.Walking, 3f, "walking");
            var side = awayFrom != null ? ball - awayFrom.Value : _level.Avatar.transform.position - ball;
            PlaceHamster(FreeSpot(ball, side, distance), ball);
            Note("walk to the ball");
            yield return null;
            for (var t = 0f; _modes.Mode == PlayerMode.Walking; t += Time.deltaTime)
            {
                if (t > 6f)
                {
                    Help("the hamster did not reach the ball");
                    var near = _level.Avatar.transform.position - ball;
                    near.y = 0f;
                    PlaceHamster(ball + near.normalized, ball);
                    yield return WaitUntil(() => _modes.Mode == PlayerMode.Shooting, 1f, "the shot to start");
                    break;
                }
                Steer(NextCorner(ball) - _level.Avatar.transform.position);
                yield return null;
            }
            input.ScriptedMove = null;
        }

        IEnumerator Shoot(string beat, Vector3 target)
        {
            Note(beat);
            var ball = _level.Ball;
            var shot = _level.Shot;
            if (shot.AvailableClubs.Count > 1)
                shot.SelectClub(shot.AvailableClubs[^1]);   // the newest club
            var wanted = Yaw(target - ball.Position);
            for (var t = 0f; t < 1.4f; t += Time.deltaTime)   // turn to the target; the power marker runs meanwhile
            {
                _level.CameraRig.SetAimYaw(Mathf.MoveTowardsAngle(_level.CameraRig.AimYaw, wanted, 200f * Time.deltaTime));
                yield return null;
            }
            if (!shot.TakeScriptedShot(target, 0.4f))
            {
                Help("no shot possible");
                ball.FlyTo(target, 0f, 1.5f, 4f);
            }
            yield return WaitUntil(() => ball.IsAtRest, 6f, "the ball to land");
        }

        // The shot into the cup, the celebration, then a cut to the portal; LevelManager loads the next scene.
        IEnumerator Win(string beat)
        {
            var cup = _level.Cup();
            yield return Shoot(beat, cup + Vector3.down * 0.05f);
            yield return new WaitForSeconds(0.3f);
            if (_level.Phase == LevelPhase.Playing)
            {
                Help("the cup did not count");
                GodKeys.MeetAllGoals();
            }
            yield return CloseUp(beat + ": cup", () => cup + Vector3.up * 0.8f, new Vector3(-2.5f, 1.4f, -4f), new Vector3(-1.5f, 0.8f, -3.6f), 2.2f);

            // The exit walk is slow (1.5 m/s): move the walking hamster close to the portal.
            var scene = SceneManager.GetActiveScene().name;
            var exit = _level.Exit.WalkTarget.position;
            var hamster = _level.Avatar.transform;
            var side = cup - exit;   // the cup's side of the portal is always open ground
            side.y = 0f;
            if ((hamster.position - exit).magnitude > 4f)
                hamster.position = exit + side.normalized * 4f;
            Note("through the portal");
            _level.CameraRig.SetAimYaw(Yaw(exit - hamster.position));
            CutBehindHamster();
            yield return WaitUntil(() => SceneManager.GetActiveScene().name != scene, 12f, "the portal");
        }

        IEnumerator CloseUp(string beat, Func<Vector3> focus, Vector3 from, Vector3 to, float seconds)
        {
            StartCloseUp(beat, focus, from, to, seconds);
            yield return new WaitForSeconds(seconds);
            _focus = null;
        }

        void StartCloseUp(string beat, Func<Vector3> focus, Vector3 from, Vector3 to, float seconds)
        {
            Note(beat);
            _focus = focus;
            _avoidWalls = from.magnitude < MaxCloseUp;
            var turn = _avoidWalls ? ClearestTurn(focus(), from, to) : Quaternion.identity;
            _offsetFrom = turn * from;
            _offsetTo = turn * to;
            _shotStart = Time.time;
            _shotSeconds = seconds;
        }

        void LateUpdate()
        {
            if (_focus == null || _camera == null)
                return;
            var focus = _focus();
            var k = Mathf.SmoothStep(0f, 1f, (Time.time - _shotStart) / _shotSeconds);
            var offset = Vector3.Lerp(_offsetFrom, _offsetTo, k);
            if (_avoidWalls)   // the focus moves: come closer when something gets in the way
                offset = offset.normalized * Mathf.Max(1.5f, ClearDistance(focus, offset));
            var position = focus + offset;
            _camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(focus - position));
        }

        // The turn around the focus that keeps both ends of the camera move free of walls, or else the longest view.
        static Quaternion ClearestTurn(Vector3 focus, Vector3 from, Vector3 to)
        {
            var best = Quaternion.identity;
            var bestShare = -1f;
            for (var angle = 0; angle <= 180; angle += 30)
                foreach (var sign in new[] { 1f, -1f })
                {
                    var turn = Quaternion.Euler(0f, angle * sign, 0f);
                    var share = Mathf.Min(ClearDistance(focus, turn * from) / from.magnitude, ClearDistance(focus, turn * to) / to.magnitude);
                    if (share <= bestShare + 0.01f)
                        continue;
                    best = turn;
                    bestShare = share;
                }
            return best;
        }

        // How far the camera can go from the focus along the offset. A cast that starts inside a collider (the
        // character we look at) ignores that collider.
        static float ClearDistance(Vector3 focus, Vector3 offset) =>
            Physics.SphereCast(focus, 0.3f, offset.normalized, out var hit, offset.magnitude, ~0, QueryTriggerInteraction.Ignore)
                ? hit.distance : offset.magnitude;

        // ---- Helpers ----

        // Walk along a world direction; the camera turns after the hamster.
        void Steer(Vector3 direction)
        {
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.01f)
            {
                input.ScriptedMove = Vector2.zero;
                return;
            }
            var rig = _level.CameraRig;
            rig.SetAimYaw(Mathf.MoveTowardsAngle(rig.AimYaw, Yaw(direction), 150f * Time.deltaTime));
            // WASD is relative to the camera: turn the world direction into its frame.
            var local = Quaternion.Euler(0f, -rig.AimYaw, 0f) * direction.normalized;
            input.ScriptedMove = new Vector2(local.x, local.z);
        }

        // The next corner of the NavMesh path to the target, or the target itself without a path.
        Vector3 NextCorner(Vector3 target)
        {
            var from = _level.Avatar.transform.position;
            var path = new NavMeshPath();
            if (NavMesh.SamplePosition(from, out var start, 1f, NavMesh.AllAreas) &&
                NavMesh.SamplePosition(target, out var end, 1f, NavMesh.AllAreas) &&
                NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path) &&
                path.status == NavMeshPathStatus.PathComplete)
                foreach (var corner in path.corners)
                    if (new Vector2(corner.x - from.x, corner.z - from.z).magnitude > 0.4f)
                        return corner;
            return target;
        }

        // A clear spot at this distance from the ball: first on the wanted side, then turning away from it.
        Vector3 FreeSpot(Vector3 ball, Vector3 side, float distance)
        {
            side.y = 0f;
            side = side.sqrMagnitude > 0.01f ? side.normalized : Vector3.back;
            for (; distance >= 2f; distance -= 1f)
                for (var turn = 0; turn <= 180; turn += 20)
                    foreach (var sign in new[] { 1f, -1f })
                    {
                        var spot = ball + Quaternion.Euler(0f, turn * sign, 0f) * side * distance;
                        if (!Ground(spot, out var ground) || Mathf.Abs(ground.y - ball.y) > 0.6f)
                            continue;
                        var chest = ground + Vector3.up * 0.7f;
                        var toBall = ball + Vector3.up * 0.6f - chest;
                        if (!Physics.CheckSphere(chest, 0.4f, ~0, QueryTriggerInteraction.Ignore) &&
                            !Physics.SphereCast(chest, 0.3f, toBall.normalized, out _, toBall.magnitude - 0.5f, ~0, QueryTriggerInteraction.Ignore))
                            return ground;
                    }
            return ball + side * 1.5f;
        }

        void PlaceHamster(Vector3 position, Vector3 lookAt)
        {
            var hamster = _level.Avatar.transform;
            _walker.enabled = false;   // the CharacterController would keep its old position
            var yaw = Yaw(lookAt - position);
            hamster.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            Physics.SyncTransforms();
            _walker.enabled = true;
            _level.CameraRig.SetAimYaw(yaw);
            CutBehindHamster();
        }

        // CameraRig blends from wherever the camera is, so a cut is just putting it there.
        void CutBehindHamster()
        {
            var rotation = Quaternion.Euler(20f, _level.CameraRig.AimYaw, 0f);
            _camera.transform.SetPositionAndRotation(
                _level.Avatar.transform.position + Vector3.up * 0.8f - rotation * Vector3.forward * 4f, rotation);
        }

        // Where the ball lies after hitting a target: on the ground, on the ball's side of it.
        Vector3 InFrontOf(Transform target, float distance)
        {
            var side = _level.Ball.Position - target.position;
            side.y = 0f;
            var spot = target.position + side.normalized * distance;
            return OnGround(new Vector2(spot.x, spot.z));
        }

        Vector3 OnGround(Vector2 spot)
        {
            var point = new Vector3(spot.x, 0f, spot.y);
            return (Ground(point, out var ground) ? ground : point) + Vector3.up * 0.1f;   // the ball's radius
        }

        static bool Ground(Vector3 point, out Vector3 ground)
        {
            var found = Physics.Raycast(new Vector3(point.x, point.y + 3f, point.z), Vector3.down, out var hit, 8f, ~0, QueryTriggerInteraction.Ignore);
            ground = hit.point;
            return found;
        }

        static float Yaw(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        IEnumerator WaitUntil(Func<bool> done, float timeout, string what)
        {
            for (var t = 0f; !done(); t += Time.deltaTime)
            {
                if (t > timeout)
                {
                    Help("waited too long for " + what);
                    yield break;
                }
                yield return null;
            }
        }

        void Note(string beat)
        {
            Beat = beat;
            Debug.Log("[Autoplay] " + beat);
        }

        void Help(string problem)
        {
            Fallbacks++;
            Debug.LogWarning($"[Autoplay] {problem} (during \"{Beat}\"); going on.");
        }

        void OnGUI()
        {
            if (!showText)
                return;
            if (Time.time < _helpUntil)
                ShowcaseOverlay.Help("Autoplay   ·   0 from the menu   ·   1 / 2 / 3 level   ·   4 ending   ·   U game HUD on / off   ·   H hide text");
            if (Time.time < _cardUntil)
                ShowcaseOverlay.Card(_card);
        }
    }

    static class LevelManagerShowcaseExtensions
    {
        /// <summary>The cup's position on the ground.</summary>
        public static Vector3 Cup(this LevelManager level) => level.Goals.GetComponentInChildren<Cup>().transform.position;
    }
}
