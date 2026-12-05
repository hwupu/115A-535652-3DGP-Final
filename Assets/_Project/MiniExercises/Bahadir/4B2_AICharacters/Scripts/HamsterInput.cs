using Project3DGP.Core.Movement;
using Project3DGP.MiniEx.Bahadir.EnvEffects;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.MiniEx.Bahadir.AICharacters
{
    /// <summary>
    /// Keyboard control of the hamster. The movement itself is the game's CharacterWalker (Core): this script only
    /// feeds it the keys, like the game's PlayerModeController does.
    ///   WASD move (relative to the camera) · Left Shift sprint · Space jump
    /// It also sets the hamster Animator's "Speed" parameter, which blends its Idle and Walk clips.
    /// </summary>
    [RequireComponent(typeof(CharacterWalker))]
    public class HamsterInput : MonoBehaviour
    {
        [Tooltip("The camera (Main Camera's FollowCamera). W walks away from it.")]
        [SerializeField] FollowCamera followCamera;

        static readonly int SpeedId = Animator.StringToHash("Speed");

        CharacterWalker _walker;
        Animator _animator;

        void Awake()
        {
            _walker = GetComponent<CharacterWalker>();
            _animator = GetComponentInChildren<Animator>();
            if (_animator != null && _animator.runtimeAnimatorController == null)
                _animator = null;   // a model without clips: nothing to drive
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var move = Vector2.zero;
            if (keyboard.wKey.isPressed) move.y += 1f;
            if (keyboard.sKey.isPressed) move.y -= 1f;
            if (keyboard.dKey.isPressed) move.x += 1f;
            if (keyboard.aKey.isPressed) move.x -= 1f;

            _walker.MoveInput = move;   // the walker clamps diagonals itself
            _walker.Sprint = keyboard.leftShiftKey.isPressed;
            _walker.ReferenceYaw = followCamera != null ? followCamera.Yaw : 0f;
            if (keyboard.spaceKey.wasPressedThisFrame)
                _walker.Jump();

            if (_animator != null)
                _animator.SetFloat(SpeedId, _walker.Speed);
        }
    }
}
