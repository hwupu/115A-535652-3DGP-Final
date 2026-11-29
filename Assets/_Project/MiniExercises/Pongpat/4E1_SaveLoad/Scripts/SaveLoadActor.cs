using System;
using UnityEngine;

namespace Project3DGP.MiniEx.Pongpat.SaveLoad
{
    /// <summary>A small planar demo motor; its patrol progress is part of the saved action.</summary>
    public class SaveLoadActor : MonoBehaviour
    {
        [SerializeField] string actorId;
        [SerializeField] bool playerControlled;
        [SerializeField, Range(0.25f, 8f)] float walkSpeed = 2f;
        [SerializeField] Vector2 arenaMin = new Vector2(-8f, -8f);
        [SerializeField] Vector2 arenaMax = new Vector2(8f, 8f);
        [SerializeField] Vector3[] patrolPoints = new Vector3[0];
        [SerializeField, Min(0.1f)] float restDuration = 1.5f;

        Vector2 _moveDirection;
        int _patrolIndex;
        float _restRemaining;
        bool _initialized;

        public string ActorId => actorId;
        public bool IsPlayer => playerControlled;
        public float WalkSpeed { get => walkSpeed; set => walkSpeed = Mathf.Clamp(value, 0.25f, 8f); }
        public ActorAction Action { get; private set; }

        void Awake() => EnsureInitialized();

        void EnsureInitialized()
        {
            if (_initialized) return;
            Action = playerControlled ? ActorAction.Idle : ActorAction.Walking;
            _initialized = true;
        }

        public void Tick(float deltaTime, Vector2 playerInput)
        {
            EnsureInitialized();
            if (!isActiveAndEnabled || deltaTime <= 0f) return;
            if (Action == ActorAction.Resting)
            {
                if (playerControlled) return; // Space resumes the player; creatures rest at each waypoint.
                _restRemaining = Mathf.Max(0f, _restRemaining - deltaTime);
                if (_restRemaining > 0f) return;
                Action = ActorAction.Walking;
            }

            if (playerControlled)
            {
                _moveDirection = Vector2.ClampMagnitude(playerInput, 1f);
                Action = _moveDirection.sqrMagnitude > 0.001f ? ActorAction.Walking : ActorAction.Idle;
                Move(new Vector3(_moveDirection.x, 0f, _moveDirection.y) * (walkSpeed * deltaTime));
                return;
            }
            if (Action == ActorAction.Idle || patrolPoints == null || patrolPoints.Length == 0) return;

            var offset = patrolPoints[_patrolIndex] - transform.position;
            offset.y = 0f;
            var direction = offset.normalized;
            _moveDirection = new Vector2(direction.x, direction.z);
            var distance = Mathf.Min(offset.magnitude, walkSpeed * deltaTime);
            Move(direction * distance);
            if (offset.magnitude <= walkSpeed * deltaTime)
            {
                _patrolIndex = (_patrolIndex + 1) % patrolPoints.Length;
                Action = ActorAction.Resting;
                _restRemaining = restDuration;
                _moveDirection = Vector2.zero;
            }
        }

        void Move(Vector3 displacement)
        {
            var position = transform.position + displacement;
            position.x = Mathf.Clamp(position.x, arenaMin.x, arenaMax.x);
            position.z = Mathf.Clamp(position.z, arenaMin.y, arenaMax.y);
            transform.position = position;
            if (displacement.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(displacement, Vector3.up);
        }

        public void ToggleRest()
        {
            EnsureInitialized();
            Action = Action == ActorAction.Resting
                ? (playerControlled ? ActorAction.Idle : ActorAction.Walking) : ActorAction.Resting;
            _restRemaining = Action == ActorAction.Resting ? restDuration : 0f;
            _moveDirection = Vector2.zero;
        }

        public ActorState CaptureState()
        {
            // A parent's Awake may run before its children; capture the same initial state either way.
            EnsureInitialized();
            return new ActorState
            {
                HasState = true,
                Id = actorId,
                Position = transform.position,
                Rotation = transform.rotation,
                WalkSpeed = walkSpeed,
                Action = Action,
                MoveDirection = _moveDirection,
                PatrolIndex = _patrolIndex,
                RestRemaining = _restRemaining
            };
        }

        public bool CanRestore(ActorState state, out string error)
        {
            error = "Invalid state for actor " + actorId + ".";
            if (state == null || !state.HasState || string.IsNullOrWhiteSpace(actorId) || state.Id != actorId)
                return false;
            if (!Finite(state.Position.x) || !Finite(state.Position.y) || !Finite(state.Position.z) ||
                !Finite(state.Rotation.x) || !Finite(state.Rotation.y) ||
                !Finite(state.Rotation.z) || !Finite(state.Rotation.w) ||
                !Finite(state.WalkSpeed) || state.WalkSpeed < 0.25f || state.WalkSpeed > 8f ||
                !Finite(state.MoveDirection.x) || !Finite(state.MoveDirection.y) ||
                state.MoveDirection.sqrMagnitude > 1.01f ||
                !Finite(state.RestRemaining) || state.RestRemaining < 0f ||
                state.Action < ActorAction.Idle || state.Action > ActorAction.Resting)
                return false;
            var rotationLength = state.Rotation.x * state.Rotation.x + state.Rotation.y * state.Rotation.y +
                state.Rotation.z * state.Rotation.z + state.Rotation.w * state.Rotation.w;
            if (Mathf.Abs(rotationLength - 1f) > 0.01f) return false;
            if (state.PatrolIndex < 0 || (playerControlled ? state.PatrolIndex != 0 :
                patrolPoints == null || state.PatrolIndex >= patrolPoints.Length))
                return false;
            error = null;
            return true;
        }

        // The demo validates EVERY actor first, so no actor changes when a later record is bad.
        public void RestoreState(ActorState state)
        {
            if (!CanRestore(state, out var error)) throw new ArgumentException(error, nameof(state));
            _initialized = true;
            transform.SetPositionAndRotation(state.Position, state.Rotation);
            walkSpeed = state.WalkSpeed;
            Action = state.Action;
            _moveDirection = state.MoveDirection;
            _patrolIndex = state.PatrolIndex;
            _restRemaining = state.RestRemaining;
        }

        static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
