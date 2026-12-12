using System.Collections;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// L2 finish feel (#75), without changing the shared Cup / GolfBall / LevelManager code:
    /// when the ball goes into the cup (Cup.Reached; the cup is always the last goal, so this is the win), the ball
    /// sinks into the hole and disappears, and a win sound plays while the hamster walks to the portal.
    ///   Sink: the ball's Rigidbody turns kinematic (physics no longer moves it), then the ball slides to the cup's
    ///   centre and down by sinkDepth over sinkSeconds (ease-in), shrinking, and its renderers turn off.
    /// After the win the ball is not needed any more (LevelManager stops play and walks the avatar to the exit).
    /// </summary>
    public class DesertHoleFinish : MonoBehaviour
    {
        [SerializeField] Cup cup;
        [SerializeField] GolfBall ball;
        [Tooltip("Seconds for the ball to drop into the hole.")]
        [SerializeField] float sinkSeconds = 0.35f;
        [Tooltip("How far below the cup's surface the ball sinks before it disappears (m).")]
        [SerializeField] float sinkDepth = 0.3f;
        [Tooltip("Played once on the win (2D, e.g. Freesound sfx_fanfare_580310).")]
        [SerializeField] AudioClip winSound;
        [SerializeField, Range(0f, 1f)] float winVolume = 0.8f;

        bool _done;

        void OnEnable()
        {
            if (cup != null)
                cup.Reached += OnReached;
        }

        void OnDisable()
        {
            if (cup != null)
                cup.Reached -= OnReached;
        }

        void OnReached(LevelGoal _)
        {
            if (_done)
                return;
            _done = true;
            DesertAudio.Play2D(winSound, winVolume);
            if (ball != null)
                StartCoroutine(Sink());
        }

        IEnumerator Sink()
        {
            if (ball.TryGetComponent<Rigidbody>(out var body))
            {
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }
                body.isKinematic = true;
            }

            var t = ball.transform;
            var from = t.position;
            var to = new Vector3(cup.transform.position.x, cup.transform.position.y - sinkDepth, cup.transform.position.z);
            var scale = t.localScale;
            for (var time = 0f; time < sinkSeconds; time += Time.deltaTime)
            {
                var k = time / sinkSeconds;
                t.position = Vector3.Lerp(from, to, k * k);   // ease in: starts slow, falls faster
                t.localScale = scale * (1f - 0.5f * k);
                yield return null;
            }
            foreach (var renderer in ball.GetComponentsInChildren<Renderer>())
                renderer.enabled = false;
        }
    }
}
