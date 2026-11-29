using System.Collections;
using Project3DGP.Game.Golf;
using UnityEngine;

namespace Project3DGP.Game.Surfaces
{
    /// <summary>
    /// Diagnostic scene only (#17). Launches the Editor-authored balls once; creates no objects.
    /// Stop and press Play again to repeat the same comparison with the current material settings.
    /// </summary>
    public sealed class SurfacePhysicsRampDemo : MonoBehaviour
    {
        [SerializeField] GolfBall[] rampBalls;
        [SerializeField] Rigidbody[] slidingBlocks;
        [SerializeField] Vector3 rampDirection;
        [SerializeField] GolfBall wallBall;
        [SerializeField] Collider ricochetWall;
        [SerializeField] GolfBall waterBall;
        [SerializeField] Collider waterTrigger;

        bool _enteredWater;
        bool _hitWall;

        void OnEnable()
        {
            if (wallBall != null)
                wallBall.Collided += OnWallCollision;
            if (waterBall != null)
            {
                waterBall.WentOutOfBounds += OnWaterEntered;
                waterBall.CameToRest += OnWaterRest;
            }
        }

        void OnDisable()
        {
            if (wallBall != null)
                wallBall.Collided -= OnWallCollision;
            if (waterBall != null)
            {
                waterBall.WentOutOfBounds -= OnWaterEntered;
                waterBall.CameToRest -= OnWaterRest;
            }
        }

        IEnumerator Start()
        {
            if (rampBalls == null || rampBalls.Length != 3 || slidingBlocks == null || slidingBlocks.Length != 3 ||
                wallBall == null || ricochetWall == null || waterBall == null || waterTrigger == null)
            {
                Debug.LogError("[Surface Physics Ramp] Missing diagnostic references; recreate the test scene with the Magic menu.", this);
                yield break;
            }

            var starts = new Vector3[slidingBlocks.Length];
            for (var i = 0; i < starts.Length; i++)
            {
                if (slidingBlocks[i] == null || rampBalls[i] == null)
                {
                    Debug.LogError("[Surface Physics Ramp] A lane has a missing ball or sliding block.", this);
                    yield break;
                }
                starts[i] = slidingBlocks[i].position;
            }

            // Let the kinematic golf balls establish ground contact before launching them.
            yield return new WaitForFixedUpdate();
            foreach (var ball in rampBalls)
                ball.Hit(rampDirection.normalized * 0.5f);
            wallBall.Hit(Vector3.forward * 9f);
            waterBall.Hit(Vector3.forward * 6f);
            Debug.Log("[Surface Physics Ramp] Started Grass / Sand / Ice lanes, Wall ricochet and Water reset. " +
                      "Sliding blocks isolate friction; the golf balls retain the game's damping and rest rules.", this);

            yield return new WaitForSeconds(2f);
            for (var i = 0; i < starts.Length; i++)
            {
                var distance = Vector3.Dot(slidingBlocks[i].position - starts[i], rampDirection.normalized);
                Debug.Log($"[Surface Physics Ramp] {slidingBlocks[i].name}: {distance:F2} m downhill after 2 s.", slidingBlocks[i]);
            }
            if (!_hitWall)
                Debug.LogWarning("[Surface Physics Ramp] No wall contact yet. Check the Wall lane and its material after tuning.", wallBall);
            if (!_enteredWater)
                Debug.LogWarning("[Surface Physics Ramp] No water reset yet. Check the Water lane and trigger after tuning.", waterBall);
        }

        void OnWallCollision(Collision collision)
        {
            if (_hitWall || collision.collider != ricochetWall)
                return;
            _hitWall = true;
            Debug.Log("[Surface Physics Ramp] Wall contact: check that the ball rebounds away from RicochetWall.", wallBall);
        }

        void OnWaterEntered() => _enteredWater = true;

        void OnWaterRest()
        {
            if (!_enteredWater)
                return;
            var sphere = waterBall.GetComponent<SphereCollider>();
            var overlaps = Physics.ComputePenetration(sphere, sphere.transform.position, sphere.transform.rotation,
                waterTrigger, waterTrigger.transform.position, waterTrigger.transform.rotation, out _, out _);
            if (overlaps)
                Debug.LogError("[Surface Physics Ramp] Water reset left the golf ball inside the trigger.", waterBall);
            else
                Debug.Log("[Surface Physics Ramp] Water reset: golf ball returned outside the InvalidZone trigger.", waterBall);
        }
    }
}
