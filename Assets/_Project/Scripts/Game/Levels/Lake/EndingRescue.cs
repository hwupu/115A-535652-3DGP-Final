using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>The Lake's exit walk loads Ending. Play its authored tableau once before the run summary.</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class EndingRescue : MonoBehaviour
    {
        [SerializeField] GameObject results;
        [SerializeField] Camera stageCamera;
        [SerializeField] Transform ball, gate, cat, princess;
        [SerializeField] Animator heroAnimator, catAnimator, princessAnimator;
        [SerializeField] ParticleSystem sparks, confetti;
        [SerializeField] AudioSource chime;
        [SerializeField] Text caption;

        const float Unlock = 1.15f, Escape = 2.35f, Safe = 4.1f, Return = 4.85f, Catch = 6.4f;
        float elapsed;
        Vector3 closed, guard, captive;

        void Awake()
        {
            results.SetActive(false);
            closed = gate.localPosition;
            guard = cat.localPosition;
            captive = princess.localPosition;
            princessAnimator.SetBool("Scared", true);
            catAnimator.SetInteger("State", 2); // Suspicious
            Pose(0f);
        }

        void Update()
        {
            var keys = Keyboard.current;
            if (keys != null && (keys.escapeKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame))
            {
                Finish();
                return;
            }
            // Keep the first frame visible even after a slow scene load.
            Tick(Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }

        internal void Tick(float seconds)
        {
            var previous = elapsed;
            elapsed += seconds;
            if (previous < Unlock && elapsed >= Unlock)
            {
                sparks.Play();
                chime.PlayOneShot(chime.clip, GameSession.Instance != null ? GameSession.Instance.Data.Settings.SfxVolume : 1f);
                catAnimator.SetInteger("State", 3); // Searching
                princessAnimator.SetBool("Scared", false);
                caption.text = "Sir Grumblepaws took the bait!";
            }
            if (previous < Escape && elapsed >= Escape)
                princessAnimator.SetFloat("Speed", 1f);
            if (previous < Safe && elapsed >= Safe)
            {
                princessAnimator.SetFloat("Speed", 0f);
                princessAnimator.SetTrigger("Wave");
                caption.text = "The princess slipped free!";
            }
            if (previous < Return && elapsed >= Return)
                caption.text = "One more round, Sir Grumblepaws?";
            if (previous < Catch && elapsed >= Catch)
            {
                heroAnimator.SetTrigger("Celebrate");
                princessAnimator.SetTrigger("Cheer");
                confetti.Play();
            }
            Pose(elapsed);
            if (elapsed >= 7.8f) Finish();
        }

        void Pose(float t)
        {
            // Widen the lens on narrow screens to keep both ends of the chase in frame.
            stageCamera.fieldOfView = Mathf.Max(30f, 2f * Mathf.Rad2Deg * Mathf.Atan(0.51f / stageCamera.aspect));
            ball.localPosition = BallAt(t);
            ball.localRotation = Quaternion.Euler(0f, 0f, -ball.localPosition.x * Mathf.Rad2Deg / 0.15f);
            float lift = Ease(t, Unlock, 2.1f);
            gate.localPosition = closed + Vector3.up * (2.15f * lift);
            gate.localScale = new Vector3(1f, 1f - lift, 1f);
            if (gate.gameObject.activeSelf && lift >= 1f) gate.gameObject.SetActive(false);

            // Two bounds across the ice, a turn to face the hamsters and a short nudge.
            float chase = Mathf.InverseLerp(1.65f, 3.45f, t);
            float hop = Mathf.Repeat(chase * 2f, 1f);
            float nudge = Ease(t, 4.5f, Return) - Ease(t, Return, 5.3f);
            cat.localPosition = guard + new Vector3(2.21f * chase - 0.23f * nudge, 1.45f * hop * (1f - hop), -0.46f * chase);
            float turn = Ease(t, 1.15f, 1.7f) - Ease(t, 3.1f, 3.75f);
            cat.localRotation = Quaternion.Euler(18f * nudge, 215f - 95f * turn, 0f);

            // Clear the bars before heading left to the hero.
            float walk = Ease(t, Escape, 3.2f);
            float meet = Ease(t, 3.1f, Safe);
            princess.localPosition = captive + Vector3.back * (1.65f * walk) + Vector3.left * (1.48f * meet);
            princess.localRotation = Quaternion.Euler(0f, 180f + 78f * Ease(t, 2.9f, 3.3f) - 110f * Ease(t, 3.8f, 4.35f), 0f);
        }

        static float Ease(float t, float start, float end) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(start, end, t));

        internal static Vector3 BallAt(float t)
        {
            var latch = new Vector3(-0.4f, 1.95f, -0.24f);
            var first = new Vector3(1.5f, 0.15f, -1.25f);
            var second = new Vector3(2.75f, 0.15f, -1.25f);
            var stop = new Vector3(3.12f, 0.15f, -1.25f);
            if (t < Unlock) return Arc(new Vector3(-4.9f, 0.2f, -1f), latch, t / Unlock, 0.76f);
            if (t < 2.1f) return Arc(latch, first, Mathf.InverseLerp(Unlock, 2.1f, t), 0.55f);
            if (t < 2.85f) return Arc(first, second, Mathf.InverseLerp(2.1f, 2.85f, t), 0.83f);
            if (t < 3.3f) return Arc(second, stop, Mathf.InverseLerp(2.85f, 3.3f, t), 0.27f);
            float remaining = 1f - Mathf.InverseLerp(Return, Catch, t);
            return Vector3.Lerp(stop, new Vector3(-2.42f, 0.15f, -1f), 1f - remaining * remaining);
        }

        static Vector3 Arc(Vector3 from, Vector3 to, float u, float height) =>
            Vector3.Lerp(from, to, u) + Vector3.up * (4f * height * u * (1f - u));

        public void Finish()
        {
            gameObject.SetActive(false);
            results.SetActive(true);
        }
    }
}
