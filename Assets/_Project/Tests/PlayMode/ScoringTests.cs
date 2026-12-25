using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Project3DGP.Game.Tests
{
    /// <summary>Real cup triggers, cup-last goals, retry, HUD strokes and level scores (#18, #43).</summary>
    public class ScoringTests
    {
        readonly List<GameObject> _objects = new();
        readonly List<Object> _assets = new();
        readonly List<Scene> _scenes = new();

        [SetUp]
        public void SetUp() => Time.timeScale = 4f;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            foreach (var go in _objects)
                if (go != null) Object.DestroyImmediate(go);
            _objects.Clear();
            for (var i = _assets.Count - 1; i >= 0; i--)
                if (_assets[i] != null) Object.DestroyImmediate(_assets[i]);
            _assets.Clear();
            foreach (var scene in _scenes)
                if (scene.IsValid() && scene.isLoaded)
                    yield return SceneManager.UnloadSceneAsync(scene);
            _scenes.Clear();
        }

        GameObject Track(GameObject go)
        {
            _objects.Add(go);
            return go;
        }

        Cup MakeCup(Transform parent = null)
        {
            var go = Track(new GameObject("Cup"));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, 10f, 0f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1f, 1f, 2f);
            return go.AddComponent<Cup>();
        }

        GolfBall MakeBall(bool compound = false)
        {
            var go = Track(new GameObject("GolfBall"));
            go.transform.position = new Vector3(-2f, 10f, 0f);
            go.AddComponent<SphereCollider>().radius = 0.1f;
            go.AddComponent<Rigidbody>().useGravity = false;
            var ball = go.AddComponent<GolfBall>();
            if (compound)
            {
                var child = new GameObject("Extra collider");
                child.transform.SetParent(go.transform, false);
                child.transform.localPosition = new Vector3(0f, 0f, 0.3f);
                child.AddComponent<SphereCollider>().radius = 0.1f;
                // Only the child can touch the cup: recognition must use attachedRigidbody.
                go.GetComponent<SphereCollider>().enabled = false;
            }
            return ball;
        }

        static IEnumerator RollThroughCup(GolfBall ball)
        {
            var start = new Vector3(-2f, 10f, 0f);
            ball.GetComponent<Rigidbody>().position = start;
            ball.transform.position = start;
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            ball.Hit(Vector3.right * 4f);
            for (var i = 0; i < 45; i++)
                yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Cup_RecognizesBallThroughAttachedBody_OncePerAttempt()
        {
            var cup = MakeCup();
            var ball = MakeBall(compound: true);
            var reached = 0;
            cup.Reached += goal =>
            {
                Assert.That(goal, Is.SameAs(cup));
                reached++;
            };

            yield return RollThroughCup(ball);
            yield return RollThroughCup(ball);
            Assert.That(cup.IsMet, Is.True);
            Assert.That(reached, Is.EqualTo(1), "compound contacts and re-entry still complete once");

            cup.ResetGoal();
            Assert.That(cup.IsMet, Is.False);
            yield return RollThroughCup(ball);
            Assert.That(reached, Is.EqualTo(2), "retry permits exactly one new completion");
        }

        [UnityTest]
        public IEnumerator Cup_IgnoresNonBallRigidbodies()
        {
            var cup = MakeCup();
            var other = Track(new GameObject("Not a golf ball"));
            other.transform.position = new Vector3(-2f, 10f, 0f);
            other.AddComponent<SphereCollider>().radius = 0.1f;
            var body = other.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.linearVelocity = Vector3.right * 4f;
            var reached = 0;
            cup.Reached += _ => reached++;

            for (var i = 0; i < 45; i++)
                yield return new WaitForFixedUpdate();

            Assert.That(other.transform.position.x, Is.GreaterThan(0.6f), "the non-ball crossed the trigger");
            Assert.That(cup.IsMet, Is.False);
            Assert.That(reached, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Cup_NotAccepting_IgnoresBallUntilANewAcceptingEntry()
        {
            var cup = MakeCup();
            var ball = MakeBall();
            cup.Accepting = false;
            yield return RollThroughCup(ball);
            Assert.That(cup.IsMet, Is.False);

            cup.Accepting = true;
            yield return RollThroughCup(ball);
            Assert.That(cup.IsMet, Is.True);
        }

        BallHitTarget MakeTarget(Transform parent, string name)
        {
            var go = Track(new GameObject(name));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(20f, 10f, 0f);
            go.AddComponent<BoxCollider>();
            return go.AddComponent<BallHitTarget>();
        }

        [UnityTest]
        public IEnumerator Goals_AllowTargetsInAnyOrder_KeepCupLast_AndResetForRetry()
        {
            var root = Track(new GameObject("Goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var first = MakeTarget(root.transform, "First target");
            var second = MakeTarget(root.transform, "Second target");
            var cup = MakeCup(root.transform);
            var progress = new List<(int, int)>();
            var completed = 0;
            goals.ProgressChanged += (met, total) => progress.Add((met, total));
            goals.AllMet += () => completed++;
            root.SetActive(true);
            var ball = MakeBall();
            yield return null;

            Assert.That(goals.Total, Is.EqualTo(3));
            Assert.That(goals.MetCount, Is.Zero);
            Assert.That(cup.Accepting, Is.False);
            yield return RollThroughCup(ball);
            Assert.That(cup.IsMet, Is.False);

            second.ForceMet();
            Assert.That(goals.MetCount, Is.EqualTo(1));
            Assert.That(cup.Accepting, Is.False);
            first.ForceMet();
            Assert.That(cup.Accepting, Is.True);
            Assert.That(completed, Is.Zero, "all targets alone do not finish the hole");

            yield return RollThroughCup(ball);
            yield return RollThroughCup(ball);
            Assert.That(goals.MetCount, Is.EqualTo(3));
            Assert.That(completed, Is.EqualTo(1));
            Assert.That(progress, Does.Contain((1, 3)));
            Assert.That(progress, Does.Contain((2, 3)));
            Assert.That(progress, Does.Contain((3, 3)));

            goals.ResetGoals();
            Assert.That(goals.MetCount, Is.Zero);
            Assert.That(first.IsMet || second.IsMet || cup.IsMet, Is.False);
            Assert.That(cup.Accepting, Is.False);
            Assert.That(progress[progress.Count - 1], Is.EqualTo((0, 3)));

            first.ForceMet();
            second.ForceMet();
            yield return RollThroughCup(ball);
            Assert.That(completed, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator Goals_OnlyCup_StartsAcceptingAndCompletesOnceAcrossReenable()
        {
            var root = Track(new GameObject("Goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var cup = MakeCup(root.transform);
            var completed = 0;
            goals.AllMet += () => completed++;
            root.SetActive(true);
            yield return null;
            Assert.That(cup.Accepting, Is.True);

            goals.enabled = false;
            goals.enabled = true;
            goals.enabled = false;
            goals.enabled = true;
            var ball = MakeBall();
            yield return RollThroughCup(ball);
            Assert.That(completed, Is.EqualTo(1), "enabling again must not duplicate subscriptions");
            goals.enabled = false;
            goals.enabled = true;
            yield return null;
            Assert.That(completed, Is.EqualTo(1), "reenabling a completed group must not complete it again");
        }

        [UnityTest]
        public IEnumerator Goals_EmptyGroupNeverCompletes()
        {
            var root = Track(new GameObject("No goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var completed = 0;
            goals.AllMet += () => completed++;
            root.SetActive(true);
            yield return null;
            goals.ResetGoals();
            Assert.That(goals.Total, Is.Zero);
            Assert.That(goals.MetCount, Is.Zero);
            Assert.That(completed, Is.Zero);
        }

        [UnityTest]
        public IEnumerator Goals_ReenableReconcilesMissedGoals_WithoutDuplicatingSubscriptions()
        {
            var root = Track(new GameObject("Goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var target = MakeTarget(root.transform, "Target");
            var cup = MakeCup(root.transform);
            var progress = new List<(int, int)>();
            var completed = 0;
            goals.ProgressChanged += (met, total) => progress.Add((met, total));
            goals.AllMet += () => completed++;
            root.SetActive(true);
            yield return null;
            progress.Clear();

            goals.enabled = false;
            target.ForceMet();
            Assert.That(progress, Is.Empty, "disabled groups unsubscribe from child events");
            goals.enabled = true;
            Assert.That(goals.MetCount, Is.EqualTo(1));
            Assert.That(cup.Accepting, Is.True);
            Assert.That(progress, Is.EqualTo(new[] { (1, 2) }), "reenabling publishes the current snapshot");

            goals.enabled = false;
            goals.enabled = true;
            goals.enabled = false;
            goals.enabled = true;
            progress.Clear();
            cup.ForceMet();
            Assert.That(progress, Is.EqualTo(new[] { (2, 2) }), "one child event produces one progress event");
            Assert.That(completed, Is.EqualTo(1));

            goals.ResetGoals();
            goals.enabled = false;
            target.ForceMet();
            cup.ForceMet();
            progress.Clear();
            goals.enabled = true;
            Assert.That(progress, Is.EqualTo(new[] { (2, 2) }));
            Assert.That(completed, Is.EqualTo(2), "a completion missed while disabled is reconciled once");
        }

        [UnityTest]
        public IEnumerator Goals_ProgressSubscriberCanReset_WithoutStaleCompletion()
        {
            var root = Track(new GameObject("Goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var cup = MakeCup(root.transform);
            var completed = 0;
            goals.AllMet += () => completed++;
            goals.ProgressChanged += (met, _) =>
            {
                if (met == 1) goals.ResetGoals();
            };
            root.SetActive(true);
            yield return null;

            cup.ForceMet();

            Assert.That(cup.IsMet, Is.False);
            Assert.That(goals.MetCount, Is.Zero);
            Assert.That(completed, Is.Zero, "the callback reset this attempt before completion could be reported");
        }

        [UnityTest]
        public IEnumerator AcceptedShot_CountsOnce_RejectedShotDoesNot_AndCupCapturesResult()
        {
            var root = Track(new GameObject("Goals"));
            root.SetActive(false);
            var goals = root.AddComponent<LevelGoals>();
            var cup = MakeCup(root.transform);
            root.SetActive(true);
            var ball = MakeBall();
            var score = Track(new GameObject("Score")).AddComponent<ScoreKeeper>();
            var actions = InputActionAsset.FromJson(File.ReadAllText("Assets/_Project/Settings/Input/GolfControls.inputactions"));
            _assets.Add(actions);
            var input = ScriptableObject.CreateInstance<GolfInput>();
            _assets.Add(input);
            input.SetActions(actions);
            var club = ScriptableObject.CreateInstance<ClubProfile>();
            _assets.Add(club);
            var shotObject = Track(new GameObject("Shot"));
            shotObject.SetActive(false);
            var shot = shotObject.AddComponent<ShotController>();
            shot.Configure(input, ball, new[] { club });
            shot.ShotTaken += score.CountStroke;
            shotObject.SetActive(true);
            LevelResult? completedResult = null;
            var completions = 0;
            goals.AllMet += () =>
            {
                completedResult = score.BuildResult(37.5f);
                completions++;
            };
            yield return null;

            Assert.That(shot.TakeScriptedShot(cup.transform.position, 0f), Is.True);
            Assert.That(score.Strokes, Is.EqualTo(1));
            Assert.That(shot.TakeScriptedShot(cup.transform.position, 0f), Is.False, "a second shot during flight is rejected");
            Assert.That(score.Strokes, Is.EqualTo(1));
            var deadline = Time.time + 3f;
            while (!completedResult.HasValue && Time.time < deadline)
                yield return new WaitForFixedUpdate();

            Assert.That(completedResult.HasValue, Is.True, "the actual scripted ball entered the cup trigger");
            Assert.That(completions, Is.EqualTo(1));
            Assert.That(completedResult.Value.Strokes, Is.EqualTo(1));
            Assert.That(completedResult.Value.RemainingSeconds, Is.EqualTo(37.5f));
            Assert.That(completedResult.Value.Score, Is.EqualTo(9_737));
            Assert.That(completedResult.Value.LevelId, Is.EqualTo(score.gameObject.scene.name));
            score.CountStroke(default);
            Assert.That(completedResult.Value.Strokes, Is.EqualTo(1), "a result remains a snapshot of completion");
        }

        [Test]
        public void Score_OneFewerStrokeBeatsEvenTheLongestTimeBonus()
        {
            var score = Track(new GameObject("Score")).AddComponent<ScoreKeeper>();
            score.CountStroke(default);
            var fewerStrokes = score.BuildResult(0f);
            score.CountStroke(default);
            var faster = score.BuildResult(250f);

            Assert.That(fewerStrokes.Score, Is.GreaterThan(faster.Score));
        }

        [TestCase(3, 37.99f, 9_137)]
        [TestCase(3, 38f, 9_138)]
        [TestCase(34, 201f, 1)]
        [TestCase(34, 0f, 0)]
        public void Score_CountsWholeSecondsThenClampsTotal(int strokes, float seconds, int expected)
        {
            var score = Track(new GameObject("Score")).AddComponent<ScoreKeeper>();
            for (int i = 0; i < strokes; i++)
                score.CountStroke(default);

            var result = score.BuildResult(seconds);
            Assert.That(result.Score, Is.EqualTo(expected));
            Assert.That(result.RemainingSeconds, Is.EqualTo(seconds));
        }

        [Test]
        public void Score_ImplementsHudContract_CountsEachShot_AndNotifiesReset()
        {
            var score = Track(new GameObject("Score")).AddComponent<ScoreKeeper>();
            IStrokeCounter hud = score;
            var changes = new List<int>();
            hud.StrokesChanged += changes.Add;

            score.CountStroke(new ShotInfo(null, 0f, 0.2f, Vector3.forward));
            score.CountStroke(new ShotInfo(null, 90f, 1f, Vector3.right));
            Assert.That(hud.Strokes, Is.EqualTo(2));
            score.ResetScore();
            Assert.That(hud.Strokes, Is.Zero);
            Assert.That(changes, Is.EqualTo(new[] { 1, 2, 0 }));
        }

        [UnityTest]
        public IEnumerator Score_ResultsAndCountsBelongToTheirOwnLevelScene()
        {
            var scores = new List<ScoreKeeper>();
            foreach (var level in new[] { "L1_Garden", "L2_Desert", "L3_Lake" })
            {
                var scene = SceneManager.CreateScene(level);
                _scenes.Add(scene);
                var go = Track(new GameObject("Score"));
                SceneManager.MoveGameObjectToScene(go, scene);
                var score = go.AddComponent<ScoreKeeper>();
                scores.Add(score);
                for (var i = 0; i < scores.Count; i++)
                    score.CountStroke(default);
                var result = score.BuildResult(37.5f);
                Assert.That(result.LevelId, Is.EqualTo(level));
                Assert.That(result.Strokes, Is.EqualTo(scores.Count));
                Assert.That(result.RemainingSeconds, Is.EqualTo(37.5f));
            }

            scores[1].ResetScore();
            Assert.That(scores[0].Strokes, Is.EqualTo(1));
            Assert.That(scores[1].Strokes, Is.Zero);
            Assert.That(scores[2].Strokes, Is.EqualTo(3));
            yield return null;
        }
    }
}
