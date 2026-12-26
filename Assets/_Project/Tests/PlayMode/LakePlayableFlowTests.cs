using System.Collections;
using System.Linq;
using NUnit.Framework;
using Project3DGP.Core.Cameras;
using Project3DGP.Core.UI;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Levels.Lake;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using Project3DGP.Game.UI;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>Exercise the real saved Lake's startup and goal-to-exit flow; physical shot balance stays a human check.</summary>
    public class LakePlayableFlowTests
    {
        Scene _lake, _previous;
        GameSession _ownedSession;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            if (_previous.IsValid() && _previous.isLoaded)
                SceneManager.SetActiveScene(_previous);
            if (_lake.IsValid() && _lake.isLoaded)
                yield return SceneManager.UnloadSceneAsync(_lake);
            if (_ownedSession != null)
                Object.Destroy(_ownedSession.gameObject);
            yield return null;
        }

        [UnitySetUp]
        public IEnumerator OpenLake()
        {
            _previous = SceneManager.GetActiveScene();
            var previousSession = GameSession.Instance;
            SceneManager.sceneLoaded += ConfigureHeadlessPreview;
            try
            {
                yield return SceneManager.LoadSceneAsync("Assets/_Project/Scenes/L3_Lake.unity", LoadSceneMode.Additive);
            }
            finally
            {
                SceneManager.sceneLoaded -= ConfigureHeadlessPreview;
            }
            _lake = SceneManager.GetSceneByName("L3_Lake");
            SceneManager.SetActiveScene(_lake);
            yield return null; // Let the scene's Start methods bind the authored flow and UI.
            if (GameSession.Instance != previousSession)
                _ownedSession = GameSession.Instance;
        }

        [UnityTest]
        public IEnumerator SavedLake_GroundedStepsFollowIceAndSnowAndStopInAir()
        {
            var avatar = InScene<LevelManager>().Single().Avatar;
            var steps = avatar.GetComponent<IFootstepSelector>();
            var controller = avatar.GetComponent<CharacterController>();
            var volume = InScene<GameplaySounds>().Single().Sounds.Footstep.Volume;
            yield return null;

            IEnumerator WalkOn(Vector3 point, string clip)
            {
                controller.enabled = false;
                avatar.transform.position = point + Vector3.up * 0.3f;
                controller.enabled = true;
                controller.Move(Vector3.down);
                yield return null; // Let GameplaySounds discard the teleport.
                var cue = steps.SelectFootstep();
                Assert.That(cue, Is.Not.Null, "No step on " + point);
                Assert.That(cue.Volume, Is.GreaterThan(0f).And.LessThan(volume));
                Assert.That(cue.Clips.Select(c => c.name), Is.EquivalentTo(new[] { clip + "1", clip + "2" }));

                // Prove the shared player uses this cue. The second stride must stay silent
                // even though the original SoundSet.Footstep is still populated.
                var clips = cue.Clips;
                for (int pass = 0; pass < 2; pass++)
                {
                    if (pass == 1) cue.Clips = System.Array.Empty<AudioClip>();
                    var heard = false;
                    for (int i = 0; i < 16; i++)
                    {
                        controller.Move(new Vector3(0.05f, -0.02f, 0f));
                        yield return null;
                        heard |= PlayingNear(avatar.transform.position) > 0;
                    }
                    Assert.That(heard, Is.EqualTo(pass == 0), clip + " playback, stride " + pass);
                }
                cue.Clips = clips;
            }

            var previous = Time.captureDeltaTime;
            try
            {
                Time.captureDeltaTime = 1f / 60f;
                yield return WalkOn(new Vector3(0f, 0f, 3f), "LakeIceStep");
                var snow = InScene<Collider>().Single(c => c.name == "SnowTrap_01");
                Assert.That(snow.Raycast(new Ray(snow.bounds.center + Vector3.up * 2f, Vector3.down), out var hit, 4f), Is.True);
                yield return WalkOn(hit.point, "LakeSnowStep");
                controller.Move(Vector3.up);
                Assert.That(steps.SelectFootstep(), Is.Null);
            }
            finally { Time.captureDeltaTime = previous; }
        }

        [UnityTest]
        public IEnumerator SavedLake_FirstFissureAndSoftSnowCatchUseTheSharedVoicesOnce()
        {
            var music = InScene<MusicPlayer>().Single();
            Assert.That(music.Current.name, Is.EqualTo("bgm_l3_ice_cavern_loop_368574"));
            Assert.That(music.GetComponent<AudioSource>().loop, Is.True);
            var sounds = InScene<GameplaySounds>().Single();
            var keys = new[] { LakeSounds.Fracture, LakeSounds.SnowCatch, LakeSounds.RescueChime, LakeSounds.PatrolResume };
            foreach (var key in keys)
                Assert.That(sounds.Sounds.Extras.Single(e => e.Name == key).Cue.Clips.Single().name, Is.EqualTo(key));

            var manager = InScene<LevelManager>().Single();
            var tee = InScene<LineRenderer>().Single(line => line.name == "Tee_Spine");
            Assert.That(tee.enabled, Is.False);
            manager.DangerManager.Tick(11f);
            var ice = InScene<LakeIceDanger>().Single();
            ice.Tick(0.02f);
            ice.Tick(0.02f);
            Assert.That(tee.enabled, Is.True);
            Assert.That(PlayingNear(tee.transform.position), Is.EqualTo(1));

            // Drop just above the surface so the shared high-speed bounce cannot satisfy this check.
            var snow = InScene<Collider>().Single(c => c.name == "SnowTrap_01");
            var ray = new Ray(snow.bounds.center + Vector3.up * 2f, Vector3.down);
            Assert.That(snow.Raycast(ray, out var hit, 4f), Is.True);
            var ball = manager.Ball;
            var radius = ball.GetComponent<SphereCollider>().bounds.extents.y;
            PlaceRestingBall(ball.GetComponent<Rigidbody>(), hit.point + Vector3.up * (radius + 0.04f));
            ball.Hit(Vector3.down * 0.2f);
            var landing = InScene<LakeBallSnow>().Single();
            var deadline = Time.time + 1f;
            while (landing.CatchCount == 0 && Time.time < deadline) yield return null;
            Assert.That(landing.CatchCount, Is.EqualTo(1));
            yield return new WaitForFixedUpdate();
            Assert.That(PlayingNear(hit.point), Is.EqualTo(1));
            Assert.That(Effect("FX_SnowImpact").particleCount, Is.Positive);
            Assert.That(Effect("FX_IceSkid").particleCount, Is.Zero);
        }

        ParticleSystem Effect(string name) => InScene<ParticleSystem>().Single(p => p.name == name);

        [UnityTest]
        public IEnumerator SavedLake_SkidRequiresFastGroundContactAndFadesAfterRest()
        {
            var ball = InScene<LevelManager>().Single().Ball;
            var body = ball.GetComponent<Rigidbody>();
            var skid = Effect("FX_IceSkid");
            var radius = ball.GetComponent<SphereCollider>().bounds.extents.y;
            PlaceRestingBall(body, new Vector3(0f, radius, 3f));
            ball.Hit(new Vector3(4f, 3f, 0f));
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(skid.particleCount, Is.Zero, "A lofted shot must leave the ice cleanly.");
            var deadline = Time.time + 1.5f;
            while (skid.particleCount == 0 && Time.time < deadline) yield return null;
            Assert.That(skid.particleCount, Is.Positive, "The landing should turn into a skid.");
            var streaks = new ParticleSystem.Particle[skid.main.maxParticles];
            var count = skid.GetParticles(streaks);
            Assert.That(streaks.Take(count).All(p => p.position.y < 0.1f && p.velocity.x < 0f), Is.True);
            ball.ResetToLastValid();
            yield return new WaitForSeconds(0.5f);
            Assert.That(skid.particleCount, Is.Zero);
            PlaceRestingBall(body, new Vector3(0f, radius, 3f));
            ball.Hit(Vector3.forward * 0.4f);
            yield return new WaitForFixedUpdate();
            Assert.That(skid.particleCount, Is.Zero, "Slow rolling should not spray ice.");
        }

        [UnityTest]
        public IEnumerator SavedLake_ChipsTrackOpeningVerticesAndResetWithDanger()
        {
            var danger = InScene<LevelManager>().Single().DangerManager;
            var ice = InScene<LakeIceDanger>().Single();
            var tee = InScene<LineRenderer>().Single(line => line.name == "Tee_Spine");
            var chips = Effect("FX_CrackChips");
            Assert.That(chips.particleCount, Is.Zero);
            danger.Begin();
            danger.Tick(10.05f); // Sample the first vertex before the tip advances to the next one.
            ice.Tick(0.02f);
            var origin = tee.transform.TransformPoint(tee.GetPosition(0));
            Assert.That(Vector3.Distance(chips.transform.position, origin), Is.LessThan(0.01f));
            var count = chips.particleCount;
            Assert.That(count, Is.Positive);
            danger.Pause();
            ice.Tick(1f);
            Assert.That(chips.particleCount, Is.EqualTo(count));
            Time.timeScale = 0f;
            yield return null;
            yield return null;
            Assert.That(chips.particleCount, Is.EqualTo(count));
            Time.timeScale = 1f;
            danger.Resume();
            danger.Tick(3f);
            ice.Tick(1f);
            Assert.That(Vector3.Distance(chips.transform.position, origin), Is.GreaterThan(0.8f));
            danger.ResetDanger();
            ice.Tick(0.02f);
            Assert.That(chips.particleCount, Is.Zero);
            danger.Begin();
            danger.Tick(11f);
            ice.Tick(0.02f);
            Assert.That(chips.particleCount, Is.Positive);
        }

        int PlayingNear(Vector3 position) => InScene<GameplaySounds>().Single().GetComponentsInChildren<AudioSource>()
            .Count(voice => voice.isPlaying && Vector3.Distance(voice.transform.position, position) < 0.1f);

        [UnityTest]
        public IEnumerator SavedLake_EarlyEastHitCannotSkipTheBankPuzzle()
        {
            var manager = InScene<LevelManager>().Single();
            var east = InScene<BallHitTarget>().Single(t => t.name == "EastSwitch");
            var touched = false;
            manager.Ball.Collided += hit => touched |= hit.collider.gameObject == east.gameObject;
            yield return RollInto(manager.Ball, east);
            Assert.That(touched, Is.True, "Verify an actual collision before checking rejection.");
            Assert.That(east.IsMet || east.Accepting, Is.False);
            Assert.That(manager.Goals.MetCount, Is.Zero);
            Assert.That(InScene<Cup>().Single().Accepting, Is.False);
        }

        static IEnumerator RollInto(GolfBall ball, BallHitTarget target)
        {
            PlaceRestingBall(ball.GetComponent<Rigidbody>(), target.transform.position + new Vector3(0f, 0.1f, -1f));
            ball.Hit(Vector3.forward * 3f);
            var deadline = Time.time + 0.6f;
            while (!target.IsMet && Time.time < deadline) yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator SavedLake_StartsWithMenusAndExplore_AndBothSwitchesThenCupOpenTheExit()
        {
            var manager = InScene<LevelManager>().Single();
            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Playing));
            Assert.That(manager.Danger.IsRunning, Is.True);
            Assert.That(InScene<LevelMenus>().Single().isActiveAndEnabled, Is.True);
            Assert.That(InScene<HudView>().Single().isActiveAndEnabled, Is.True);
            Assert.That(InScene<PlayerModeController>().Single().Mode, Is.EqualTo(PlayerMode.Walking));
            Assert.That(manager.Ball.IsAtRest, Is.True);
            Assert.That(InScene<GolferAvatarTestWiring>(), Is.Empty, "Only the real level flow should run.");
            Assert.That(RenderSettings.fog, Is.True);
            Assert.That(RenderSettings.skybox.shader.name, Is.EqualTo("Project3DGP/Lake/Twilight"));
            var glow = manager.Exit.GetComponentInChildren<ExitGlow>();
            Assert.That(glow.GetComponent<Light>().enabled, Is.False);
            var rescue = InScene<BallHitTarget>().Single(t => t.name == "RescueSwitch");
            var east = InScene<BallHitTarget>().Single(t => t.name == "EastSwitch");
            var marker = east.GetComponentInChildren<MinimapIcon>(true);
            var hints = InScene<DialogBar>().Single();
            var cup = InScene<Cup>().Single();
            Assert.That(east.Accepting || marker.gameObject.activeSelf || cup.Accepting, Is.False);

            var golem = InScene<LakeIceGolem>().Single();
            var puzzle = rescue.GetComponent<LakeRescuePuzzle>();
            yield return new WaitForSeconds(1f); // The idle guardian is now facing the lever.
            yield return RollInto(manager.Ball, rescue);
            Assert.That(east.Accepting, Is.False);
            Assert.That(puzzle.State, Is.EqualTo(RescueState.Turning));
            Assert.That(PlayingNear(rescue.transform.position), Is.EqualTo(2), "Lever chime plus the shared goal sound.");
            Assert.That(cup.Accepting, Is.False);
            yield return null;
            Assert.That(golem.State, Is.EqualTo(IceGolemState.TurningAway));
            var turnDeadline = Time.time + 1.5f;
            while (!east.Accepting && Time.time < turnDeadline) yield return null;
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Distracted));
            Assert.That(Vector3.Dot(golem.transform.forward, golem.transform.position - rescue.transform.position), Is.Positive);
            Assert.That(puzzle.State, Is.EqualTo(RescueState.EastSwitchReady));
            Assert.That(cup.Accepting, Is.False);
            Assert.That(marker.gameObject.activeSelf, Is.True);
            Assert.That(hints.CurrentText, Does.Contain("east"));
            yield return new WaitForSeconds(7.5f);
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Distracted));
            var patrolDeadline = Time.time + 1f;
            while (golem.State == IceGolemState.Distracted && Time.time < patrolDeadline) yield return null;
            Assert.That(golem.State, Is.Not.EqualTo(IceGolemState.Distracted));
            Assert.That(PlayingNear(golem.transform.position), Is.EqualTo(1), "The end of the distraction signals patrol.");
            Assert.That(east.Accepting, Is.True, "East lever remains available after the distraction.");
            Assert.That(cup.Accepting, Is.False);
            yield return RollInto(manager.Ball, east);
            Assert.That(PlayingNear(east.transform.position), Is.EqualTo(2));
            Assert.That(marker.gameObject.activeSelf, Is.False);
            Assert.That(hints.CurrentText, Does.Contain("Cup unlocked"));
            Assert.That(cup.Accepting, Is.True);
            cup.ForceMet();
            Assert.That(puzzle.State, Is.EqualTo(RescueState.Rescued));

            Assert.That(manager.Phase, Is.EqualTo(LevelPhase.Completed));
            Assert.That(manager.Exit.IsOpen, Is.True);
            Assert.That(glow.IsGlowing && glow.GetComponent<Light>().enabled, Is.True);
            Assert.That(manager.Danger.IsRunning, Is.False);
            Assert.That(manager.Avatar.IsWalking, Is.True, "The saved exit must start the automatic victory walk.");
            Assert.That(manager.Shot.InputEnabled, Is.False);
            // Keep this fixture in its loaded scene; the separate manual playthrough follows the walk into Ending.
            manager.Avatar.TeleportTo(manager.Ball.Position, 0f);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator SavedLake_IceGolemPatrolsFartherThanDesertAndReturnsWithoutChasingTheTee()
        {
            var golem = InScene<LakeIceGolem>().Single();
            var start = golem.transform.position;
            var deadline = Time.time + 32f;
            Time.timeScale = 3f;
            for (var leg = 0; leg < 2; leg++)
            {
                while (golem.State == IceGolemState.Idle && Time.time < deadline) yield return null;
                Assert.That(golem.State, Is.EqualTo(IceGolemState.Patrol));
                while (golem.State == IceGolemState.Patrol && Time.time < deadline) yield return null;
                Assert.That(golem.State, Is.EqualTo(IceGolemState.Idle), "The ball on the tee must stay safe.");
                var west = start.x - golem.transform.position.x;
                TestContext.WriteLine($"Patrol stop {leg + 1} at {golem.transform.position}, {west:F2} m west of the switch end.");
                if (leg == 0)
                    Assert.That(west, Is.EqualTo(26f).Within(0.5f), "Reach the west stop past the snow shelves.");
                else
                    Assert.That(Vector3.Distance(start, golem.transform.position), Is.LessThan(0.5f));
            }
        }

        [UnityTest]
        public IEnumerator SavedLake_IceGolemNoticesRestingBallBeyondDesertRange()
        {
            var golem = InScene<LakeIceGolem>().Single();
            var agent = golem.GetComponent<NavMeshAgent>();
            var ball = InScene<LevelManager>().Single().Ball.GetComponent<Rigidbody>();
            var origin = golem.transform.position;
            // Approach diagonally across the bank while the guardian is still at its first waypoint.
            void PlaceBall(float distance)
            {
                var position = origin + new Vector3(-1f, 0f, -1f).normalized * distance + Vector3.up * 0.1f;
                var path = new NavMeshPath();
                Assert.That(agent.CalculatePath(position, path) && path.status == NavMeshPathStatus.PathComplete,
                    Is.True, "Both test positions must be reachable so only distance determines detection.");
                PlaceRestingBall(ball, position);
            }

            PlaceBall(12.25f);
            yield return new WaitForSeconds(0.3f);
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Idle));
            PlaceBall(11.75f);
            yield return new WaitForSeconds(0.3f);
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Chase));
        }

        [UnityTest]
        public IEnumerator SavedLake_IceGolemCanChaseAgainFourSecondsAfterImpact()
        {
            var golem = InScene<LakeIceGolem>().Single();
            var ball = InScene<LevelManager>().Single().Ball;
            var body = ball.GetComponent<Rigidbody>();
            var target = golem.transform.position + new Vector3(-1.1f, 0.1f, 0f);
            PlaceRestingBall(body, target);
            var deadline = Time.time + 2f;
            while (ball.IsAtRest && Time.time < deadline) yield return null;
            Assert.That(ball.IsAtRest, Is.False, "Expected the first kick.");
            var impact = Time.time;

            // Put the resting ball back in reach so travel time cannot mask a short cooldown.
            ball.ResetToLastValid();
            PlaceRestingBall(body, target);
            while (golem.State != IceGolemState.Chase && Time.time < impact + 5f) yield return null;
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Chase));
            var chaseDelay = Time.time - impact;
            Assert.That(chaseDelay, Is.InRange(3.999f, 4f + Time.deltaTime + 0.001f));
            while (ball.IsAtRest && Time.time < impact + 6f) yield return null;
            Assert.That(ball.IsAtRest, Is.False, "Expected another kick before the Desert cooldown expires.");
            TestContext.WriteLine($"After impact, chase resumed at {chaseDelay:F2} s and the next kick landed at {Time.time - impact:F2} s.");
        }

        [UnityTest]
        public IEnumerator SavedLake_PatrolChasesAndKicksRestingBallWithoutSpendingAStroke()
        {
            var level = InScene<LevelManager>().Single();
            var golem = InScene<LakeIceGolem>().Single();
            var start = golem.transform.position;
            yield return new WaitForSeconds(4f);
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Patrol));
            Assert.That(Vector3.Distance(start, golem.transform.position), Is.GreaterThan(0.2f));
            var agent = golem.GetComponent<NavMeshAgent>();
            var patrolSpeed = agent.velocity.magnitude;
            Assert.That(patrolSpeed, Is.EqualTo(2.6f).Within(0.1f));
            var animator = golem.GetComponentInChildren<Animator>();
            Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Walk"), Is.True);
            var sounds = golem.GetComponentsInChildren<AudioSource>();
            var notice = sounds.Single(s => s.clip != null && s.clip.name == "sfx_golem_huh_812300");
            var kick = sounds.Single(s => s.clip != null && s.clip.name == "sfx_golem_kick_19081");
            foreach (var source in new[] { notice, kick })
            {
                Assert.That(source.playOnAwake || source.loop || source.isPlaying, Is.False);
                Assert.That(source.spatialBlend, Is.EqualTo(1f));
                Assert.That(source.rolloffMode, Is.EqualTo(AudioRolloffMode.Linear));
                Assert.That(source.minDistance, Is.EqualTo(15f));
                Assert.That(source.maxDistance, Is.EqualTo(60f));
            }
            // Leave enough room for the chase to reach full speed before the kick.
            var rest = golem.transform.position + new Vector3(-3f, 0.1f, -2f);
            var ball = level.Ball;
            PlaceRestingBall(ball.GetComponent<Rigidbody>(), rest);
            var launches = 0;
            var launchSpeed = 0f;
            ball.Launched += () =>
            {
                launches++;
                launchSpeed = ball.Velocity.magnitude; // Sample before damping or a collision changes the speed.
            };
            var deadline = Time.time + 4f;
            while (golem.State != IceGolemState.Chase && Time.time < deadline) yield return null;
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Chase));
            Assert.That(notice.isPlaying, Is.True, "Notice should play as the chase begins.");
            var chaseSpeed = 0f;
            while (launches == 0 && Time.time < deadline)
            {
                if (golem.State == IceGolemState.Chase)
                    chaseSpeed = Mathf.Max(chaseSpeed, agent.velocity.magnitude);
                Assert.That(kick.isPlaying, Is.False, "The kick must be silent until impact.");
                yield return null;
            }
            Assert.That(launches, Is.EqualTo(1));
            TestContext.WriteLine($"Ice golem speeds (m/s) — patrol {patrolSpeed:F2}, chase {chaseSpeed:F2}, kick {launchSpeed:F2}");
            Assert.That(chaseSpeed, Is.EqualTo(2.6f).Within(0.1f));
            Assert.That(launchSpeed, Is.InRange(20.999f, 25.001f));
            Assert.That(kick.isPlaying, Is.True, "Impact should play on the launch frame.");
            Assert.That(golem.State, Is.EqualTo(IceGolemState.Recover));
            Assert.That(ball.IsAtRest, Is.False);
            Assert.That(level.Strokes.Strokes, Is.Zero);
            Assert.That(level.Danger.RemainingSeconds, Is.GreaterThan(206f));
        }

        static void PlaceRestingBall(Rigidbody body, Vector3 position)
        {
            // The golem plans once. Interpolating a test teleport can send it to a point midway from the tee.
            body.interpolation = RigidbodyInterpolation.None;
            body.position = position;
            body.transform.position = position;
        }

        T[] InScene<T>() where T : Component => _lake.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

        static void ConfigureHeadlessPreview(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "L3_Lake" || SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                return;
            // URP off-screen stage/minimap rendering needs a graphics device. Only the headless flow fixture
            // disables these runtime cameras; authored assets remain unchanged and visual QA stays in the Editor.
            foreach (var camera in scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Camera>(true)))
                camera.enabled = false;
        }
    }
}
