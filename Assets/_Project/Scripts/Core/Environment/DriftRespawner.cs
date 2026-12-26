using System.Collections.Generic;
using UnityEngine;

namespace Project3DGP.Core.Environment
{
    /// <summary>
    /// Recycles a few loose objects that drift through an area, e.g. tumbleweed bushes rolling with the wind.
    /// The objects are placed in the scene by hand as children of this object (no spawning at runtime).
    /// An object is recycled (hidden, then after a random delay put back at a random spawn point) when:
    ///   - it touches one of the despawn zones (e.g. a trigger box in front of the wall at the end of the wind), or
    ///   - it leaves the area box, or
    ///   - it has been almost still for stuckTime seconds (stuck against something), or
    ///   - it has been alive longer than maxLifetime.
    /// The wind itself comes from the zone (SandWindZone pushes every loose Rigidbody inside it).
    /// </summary>
    public class DriftRespawner : MonoBehaviour
    {
        [Tooltip("Optional. Empty = every Rigidbody among this object's children is used. Only objects IN THE SCENE work, not prefab files from the Project window.")]
        [SerializeField] Rigidbody[] objects;
        [Tooltip("Where an object reappears: empty GameObjects INSIDE the area, on the upwind side. Their blue Z arrow is the start direction.")]
        [SerializeField] Transform[] spawnPoints;
        [Tooltip("Leaving this collider's box sends the object back to a spawn point (e.g. the wind zone's trigger).")]
        [SerializeField] Collider area;
        [Tooltip("Touching any of these colliders recycles the object at once (e.g. a trigger box in front of the end wall).")]
        [SerializeField] Collider[] despawnZones;
        [Tooltip("Random wait (s) before reappearing: x = min, y = max.")]
        [SerializeField] Vector2 respawnDelay = new Vector2(0.5f, 3f);
        [Tooltip("Speed (m/s) along the spawn point's blue Z arrow when an object reappears.")]
        [SerializeField] float startSpeed = 1f;
        [Tooltip("Below this speed (m/s) the object counts as stuck...")]
        [SerializeField] float stuckSpeed = 0.3f;
        [Tooltip("...and after this many seconds of being stuck it is recycled.")]
        [SerializeField] float stuckTime = 1.5f;
        [Tooltip("Safety: an object alive longer than this (s) is recycled.")]
        [SerializeField] float maxLifetime = 30f;

        readonly List<Rigidbody> _bodies = new List<Rigidbody>();
        readonly List<Collider> _colliders = new List<Collider>();
        float[] _wait;    // > 0: hidden, counting down to reappear
        float[] _age;     // time alive since it last appeared
        float[] _still;   // time spent below stuckSpeed
        int _lastPoint = -1;

        void Start()
        {
            // Collect the objects: the list (scene objects only) plus all child rigidbodies, without duplicates.
            if (objects != null)
                foreach (var body in objects)
                {
                    if (body == null)
                        continue;
                    if (!body.gameObject.scene.IsValid())
                    {
                        Debug.LogWarning($"[DriftRespawner] '{body.name}' in Objects is a prefab file, not a scene object: ignored. Drag the objects from the Hierarchy, or leave the list empty.", this);
                        continue;
                    }
                    Add(body);
                }
            foreach (var body in GetComponentsInChildren<Rigidbody>(true))
                Add(body);

            _wait = new float[_bodies.Count];
            _age = new float[_bodies.Count];
            _still = new float[_bodies.Count];

            if (_bodies.Count == 0)
                Debug.LogWarning("[DriftRespawner] No objects to recycle: put the bushes under this object.", this);
            foreach (var point in spawnPoints)
                if (area != null && point != null && !area.bounds.Contains(point.position))
                    Debug.LogWarning($"[DriftRespawner] {point.name} is outside the area: objects spawned there are recycled at once.", point);
        }

        void Add(Rigidbody body)
        {
            if (_bodies.Contains(body))
                return;
            _bodies.Add(body);
            _colliders.Add(body.GetComponentInChildren<Collider>());
        }

        void Update()
        {
            for (var i = 0; i < _bodies.Count; i++)
            {
                var body = _bodies[i];
                if (body == null)
                    continue;

                if (!body.gameObject.activeSelf)
                {
                    _wait[i] -= Time.deltaTime;
                    if (_wait[i] <= 0f)
                        Respawn(i);
                    continue;
                }

                _age[i] += Time.deltaTime;
                _still[i] = body.linearVelocity.magnitude < stuckSpeed ? _still[i] + Time.deltaTime : 0f;

                if (TouchesDespawnZone(i) || !InArea(body.position) || _still[i] > stuckTime || _age[i] > maxLifetime)
                    Recycle(i);
            }
        }

        void Recycle(int i)
        {
            _bodies[i].gameObject.SetActive(false);
            _wait[i] = Random.Range(respawnDelay.x, respawnDelay.y);
        }

        // Box-against-box test (axis-aligned bounds): good for trigger boxes that are not rotated much.
        bool TouchesDespawnZone(int i)
        {
            if (despawnZones == null || _colliders[i] == null)
                return false;
            var bounds = _colliders[i].bounds;
            foreach (var zone in despawnZones)
                if (zone != null && zone.enabled && zone.bounds.Intersects(bounds))
                    return true;
            return false;
        }

        bool InArea(Vector3 position)
        {
            if (area == null)
                return true;
            var bounds = area.bounds;
            bounds.Expand(1f);   // a little margin, so an object touching the edge is not recycled too early
            return bounds.Contains(position);
        }

        void Respawn(int i)
        {
            if (spawnPoints.Length == 0)
                return;

            // Random spawn point, but not the same one twice in a row (looks less repetitive).
            var index = Random.Range(0, spawnPoints.Length);
            if (spawnPoints.Length > 1 && index == _lastPoint)
                index = (index + 1) % spawnPoints.Length;
            _lastPoint = index;
            var point = spawnPoints[index];

            var body = _bodies[i];
            body.transform.SetPositionAndRotation(point.position, Random.rotation);
            body.gameObject.SetActive(true);
            body.linearVelocity = point.forward * startSpeed;
            body.angularVelocity = Vector3.zero;
            _age[i] = 0f;
            _still[i] = -1f;   // grace period: a fresh object starting slowly is not "stuck"
        }

        // Scene view: yellow spheres at the spawn points (with their start direction), red boxes for despawn zones.
        void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            if (spawnPoints != null)
                foreach (var point in spawnPoints)
                {
                    if (point == null)
                        continue;
                    Gizmos.DrawWireSphere(point.position, 0.5f);
                    Gizmos.DrawRay(point.position, point.forward * 2f);
                }
            Gizmos.color = Color.red;
            if (despawnZones != null)
                foreach (var zone in despawnZones)
                    if (zone != null)
                        Gizmos.DrawWireCube(zone.bounds.center, zone.bounds.size);
        }

        [System.Serializable]
        public struct Snapshot
        {
            public int LastPoint;
            public BodyState[] Bodies;
        }

        [System.Serializable]
        public struct BodyState
        {
            public Vector3 Position, Velocity, Spin;
            public Quaternion Rotation;
            public float Wait, Age, Still;
            public bool Active, Sleeping;
        }

        public Snapshot Capture()
        {
            var bodies = new BodyState[_bodies.Count];
            for (int i = 0; i < bodies.Length; i++)
            {
                var body = _bodies[i];
                bodies[i] = new BodyState
                {
                    Active = body.gameObject.activeSelf, Position = body.position, Rotation = body.rotation,
                    Velocity = body.linearVelocity, Spin = body.angularVelocity, Sleeping = body.IsSleeping(),
                    Wait = _wait[i], Age = _age[i], Still = _still[i]
                };
            }
            return new Snapshot { LastPoint = _lastPoint, Bodies = bodies };
        }

        public void Restore(Snapshot saved)
        {
            if (saved.Bodies == null || saved.Bodies.Length != _bodies.Count) return;
            _lastPoint = saved.LastPoint;
            for (int i = 0; i < _bodies.Count; i++)
            {
                var body = _bodies[i];
                var state = saved.Bodies[i];
                _wait[i] = state.Wait;
                _age[i] = state.Age;
                _still[i] = state.Still;
                body.gameObject.SetActive(state.Active);
                body.transform.SetPositionAndRotation(state.Position, state.Rotation);
                if (!state.Active) continue;
                body.position = state.Position;
                body.rotation = state.Rotation;
                body.linearVelocity = state.Velocity;
                body.angularVelocity = state.Spin;
                if (state.Sleeping) body.Sleep();
            }
        }
    }
}
