using System.Collections;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>Celebrate the confirmed win only. An early pass over the locked cup is silent.</summary>
    [DisallowMultipleComponent, RequireComponent(typeof(Cup))]
    public sealed class LakeHoleFinish : MonoBehaviour
    {
        [SerializeField] LevelManager level;
        [SerializeField] ParticleSystem confetti;
        [SerializeField] AudioSource victory;
        [SerializeField, Min(0.01f)] float sinkSeconds = 0.35f;
        [SerializeField, Min(0f)] float sinkDepth = 0.3f;

        void OnEnable()
        {
            if (level != null) level.LevelCompleted += Celebrate;
        }

        void OnDisable()
        {
            if (level != null) level.LevelCompleted -= Celebrate;
        }

        void Celebrate(LevelResult result)
        {
            if (confetti != null)
            {
                confetti.transform.position = transform.position;
                confetti.Play();
            }
            if (victory != null && victory.clip != null)
            {
                var session = GameSession.Instance;
                victory.PlayOneShot(victory.clip, session != null ? session.Data.Settings.SfxVolume : 1f);
            }
            StartCoroutine(Sink());
        }

        IEnumerator Sink()
        {
            var ball = level.Ball.transform;
            var body = ball.GetComponent<Rigidbody>();
            body.detectCollisions = false;
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            body.isKinematic = true;
            body.interpolation = RigidbodyInterpolation.None;
            var start = ball.position;
            var scale = ball.localScale;
            var end = transform.position + Vector3.down * sinkDepth;
            for (float elapsed = 0f; elapsed < sinkSeconds; elapsed += Time.deltaTime)
            {
                var t = elapsed / sinkSeconds;
                var position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t * 1.6f));
                position.y = Mathf.Lerp(start.y, end.y, t * t);
                ball.position = position;
                ball.localScale = scale * (1f - 0.5f * t);
                yield return null;
            }
            ball.position = end;
            foreach (var renderer in ball.GetComponentsInChildren<Renderer>())
                renderer.enabled = false;
        }
    }
}
