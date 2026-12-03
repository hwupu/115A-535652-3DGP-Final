using Project3DGP.Game.Flow;
using UnityEngine;

namespace Project3DGP.Game.Effects
{
    /// <summary>
    /// The exit lights up when it opens (#74, PO 2026-12-03 "when portal open, add glow"): the light is off while the
    /// exit is closed, then fades up to its intensity over Fade Seconds and gently pulses. Optional particles play
    /// once when it opens. Works for any LevelExit (the L1 gate, a portal in L2/L3).
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class ExitGlow : MonoBehaviour
    {
        [Tooltip("The exit to watch. Empty = the LevelExit on a parent.")]
        [SerializeField] LevelExit exit;
        [SerializeField] float fadeSeconds = 1.2f;
        [Tooltip("Pulse while open, as a fraction of the intensity (0 = steady).")]
        [SerializeField, Range(0f, 0.5f)] float pulse = 0.15f;
        [SerializeField] float pulseSpeed = 2f;
        [Tooltip("Optional: played once when the exit opens (sparkles).")]
        [SerializeField] ParticleSystem openEffect;

        Light _light;
        float _target, _openedAt = -1f;

        public bool IsGlowing => _openedAt >= 0f;

        void Awake()
        {
            _light = GetComponent<Light>();
            _target = _light.intensity;
            _light.intensity = 0f;
            _light.enabled = false;
            if (exit == null)
                exit = GetComponentInParent<LevelExit>();
        }

        void OnEnable()
        {
            if (exit == null)
                return;
            exit.Opened += OnOpened;
            if (exit.IsOpen)
                OnOpened();
        }

        void OnDisable()
        {
            if (exit != null)
                exit.Opened -= OnOpened;
        }

        void OnOpened()
        {
            if (IsGlowing)
                return;
            _openedAt = Time.time;
            _light.enabled = true;
            if (openEffect != null)
                openEffect.Play(true);
        }

        void Update()
        {
            if (!IsGlowing)
                return;
            var time = Time.time - _openedAt;
            var fade = fadeSeconds > 0f ? Mathf.Clamp01(time / fadeSeconds) : 1f;
            _light.intensity = _target * fade * (1f + pulse * Mathf.Sin(time * pulseSpeed * Mathf.PI * 2f));
        }

        internal void SetForTests(LevelExit levelExit) => exit = levelExit;
    }
}
