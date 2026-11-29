using Project3DGP.Core.Effects;
using Project3DGP.Core.Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.MiniEx.Pongpat.CharacterParticleEffects
{
    /// <summary>Reads demo controls before the walker; observes real movement after it has moved.</summary>
    [DefaultExecutionOrder(-100)]
    public class CharacterParticleEffectsDemo : MonoBehaviour
    {
        [SerializeField] CharacterWalker character;
        [SerializeField] PairedEffect runEffect;
        [SerializeField] PairedEffect jumpEffect;
        [SerializeField] PairedEffect collectEffect;
        [SerializeField] Transform[] collectibles = new Transform[0];
        [SerializeField, Min(0.1f)] float stepDistance = 1.1f;
        [SerializeField, Min(0.1f)] float collectRadius = 1f;
        [SerializeField] Vector3 feetOffset = new Vector3(0f, 0.08f, 0f);
        [SerializeField] Vector3 collectionCenterOffset = new Vector3(0f, 0.8f, 0f);

        Vector3 _startPosition;
        Quaternion _startRotation;
        Vector3 _lastPosition;
        bool[] _initiallyActive;
        float _stepTravel;
        bool _jumpedThisFrame;
        bool _skipObservation;
        bool _hasFocus = true;
        GUIStyle _hudStyle;

        public int CollectedCount { get; private set; }
        public int RunCount => runEffect != null ? runEffect.PlayCount : 0;
        public int JumpCount => jumpEffect != null ? jumpEffect.PlayCount : 0;
        public int CollectCount => collectEffect != null ? collectEffect.PlayCount : 0;

        void Awake()
        {
            if (character != null)
            {
                _startPosition = _lastPosition = character.transform.position;
                _startRotation = character.transform.rotation;
            }
            _initiallyActive = new bool[collectibles.Length];
            for (var i = 0; i < collectibles.Length; i++)
                _initiallyActive[i] = collectibles[i] != null && collectibles[i].gameObject.activeSelf;
        }

        void OnEnable()
        {
            if (character != null)
                _lastPosition = character.transform.position;
            _skipObservation = true;
        }

        void OnDisable()
        {
            ClearInput();
            _stepTravel = 0f;
            _jumpedThisFrame = false;
        }

        void OnApplicationFocus(bool hasFocus)
        {
            _hasFocus = hasFocus;
            if (!hasFocus)
                ClearInput();
        }

        void ClearInput()
        {
            if (character == null) return;
            character.MoveInput = Vector2.zero;
            character.Sprint = false;
        }

        void Update()
        {
            _jumpedThisFrame = false;
            var keyboard = Keyboard.current;
            if (!_hasFocus || keyboard == null || character == null)
            {
                ClearInput();
                return;
            }
            if (keyboard.rKey.wasPressedThisFrame)
            {
                ResetDemo();
                return;
            }

            var input = Vector2.zero;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y++;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y--;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x++;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x--;
            character.MoveInput = input;
            character.ReferenceYaw = 0f;
            character.Sprint = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
            if (keyboard.spaceKey.wasPressedThisFrame)
                TryJump();
        }

        public bool TryJump()
        {
            // Jump() rejects airborne input. The flag also prevents duplicate calls in one frame.
            if (!isActiveAndEnabled || character == null || !character.isActiveAndEnabled ||
                _jumpedThisFrame || !character.Jump())
                return false;
            _jumpedThisFrame = true;
            _stepTravel = 0f;
            if (jumpEffect != null)
                jumpEffect.PlayAt(character.transform.position + feetOffset);
            return true;
        }

        void LateUpdate()
        {
            if (character == null) return;
            var position = character.transform.position;
            var moved = position - _lastPosition;
            moved.y = 0f;
            _lastPosition = position;
            if (_skipObservation)
            {
                _skipObservation = false;
                return; // A reset/teleport is not a step or a collection event.
            }
            if (!character.isActiveAndEnabled || Time.deltaTime <= 0f)
                return;

            // Count distance actually travelled, not requested input: walking into a wall makes no dust.
            if (character.IsGrounded && !_jumpedThisFrame && character.Speed > 0.1f && moved.magnitude < 2f)
            {
                _stepTravel += moved.magnitude;
                if (_stepTravel >= Mathf.Max(0.1f, stepDistance))
                {
                    _stepTravel %= Mathf.Max(0.1f, stepDistance);
                    if (runEffect != null)
                        runEffect.PlayAt(position + feetOffset);
                }
            }
            else
                _stepTravel = 0f;

            for (var i = 0; i < collectibles.Length; i++)
                TryCollect(i);
        }

        public bool TryCollect(int index)
        {
            if (!isActiveAndEnabled || character == null || !character.isActiveAndEnabled ||
                index < 0 || index >= collectibles.Length)
                return false;
            var item = collectibles[index];
            if (item == null || !item.gameObject.activeInHierarchy)
                return false;
            var offset = item.position - (character.transform.position + collectionCenterOffset);
            if (offset.sqrMagnitude > collectRadius * collectRadius)
                return false;

            // The effect lives outside the item, so hiding the item cannot cut its sound/particles off.
            if (collectEffect == null || !collectEffect.PlayAt(item.position))
                return false;
            item.gameObject.SetActive(false);
            CollectedCount++;
            return true;
        }

        public void ResetDemo()
        {
            if (character != null)
            {
                var wasEnabled = character.enabled;
                character.enabled = false; // Also disables the controller and clears vertical velocity.
                character.transform.SetPositionAndRotation(_startPosition, _startRotation);
                character.enabled = wasEnabled;
                ClearInput();
                _lastPosition = _startPosition;
            }
            for (var i = 0; i < collectibles.Length; i++)
                if (collectibles[i] != null)
                    collectibles[i].gameObject.SetActive(_initiallyActive[i]);
            if (runEffect != null) runEffect.StopAndClear();
            if (jumpEffect != null) jumpEffect.StopAndClear();
            if (collectEffect != null) collectEffect.StopAndClear();
            CollectedCount = 0;
            _stepTravel = 0f;
            _jumpedThisFrame = false;
            _skipObservation = true;
        }

        void OnGUI()
        {
            if (_hudStyle == null)
                _hudStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
            var width = Mathf.Min(660f, Screen.width - 24f);
            GUI.Box(new Rect(12f, 12f, width, 132f), GUIContent.none);
            GUI.Label(new Rect(24f, 20f, width - 24f, 120f),
                "4.D.3 CHARACTER PARTICLE EFFECTS\n" +
                "WASD / arrows: move   Shift: sprint   Space: jump   R: reset\n" +
                "Run dust + footsteps: " + RunCount + "   Jump burst + thump: " + JumpCount + "\n" +
                "Collect sparkle + bell: " + CollectCount + "   Items collected: " + CollectedCount,
                _hudStyle);
        }
    }
}
