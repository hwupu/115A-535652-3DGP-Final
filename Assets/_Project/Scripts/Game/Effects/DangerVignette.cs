using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using UnityEngine;
using UnityEngine.Rendering;

namespace Project3DGP.Game.Effects
{
    /// <summary>
    /// Danger-state screen effect (#74, PO 2026-12-03): a Volume (red vignette profile) that stays off while the
    /// level is Normal or Warning, pulses at Critical like a heartbeat, and holds at Failed. Follows the level's
    /// danger timer (ILevelFlow.Danger); unscaled time, so the pause menu doesn't freeze it mid-pulse.
    /// </summary>
    [RequireComponent(typeof(Volume))]
    public class DangerVignette : MonoBehaviour
    {
        [Tooltip("The level's ILevelFlow. Empty = the first one in the scene at Start.")]
        [SerializeField] MonoBehaviour flow;
        [Tooltip("Pulses per second at Critical.")]
        [SerializeField] float pulseSpeed = 1.1f;
        [Tooltip("Weight range of the pulse at Critical.")]
        [SerializeField] Vector2 criticalWeight = new(0.35f, 1f);
        [Tooltip("Weight once time is up.")]
        [SerializeField, Range(0f, 1f)] float failedWeight = 0.8f;
        [Tooltip("How fast the weight follows (1/s).")]
        [SerializeField] float blendSpeed = 4f;

        Volume _volume;
        IDangerTimer _danger;
        DangerState _state;

        public DangerState State => _state;

        void Awake()
        {
            _volume = GetComponent<Volume>();
            _volume.weight = 0f;
        }

        void Start()
        {
            _danger = LevelFlowFinder.Find(flow)?.Danger;
            if (_danger == null)
                return;
            _danger.StateChanged += OnStateChanged;
            _state = _danger.State;
        }

        void OnDestroy()
        {
            if (_danger != null)
                _danger.StateChanged -= OnStateChanged;
        }

        void OnStateChanged(DangerState state) => _state = state;

        /// <summary>The weight the volume heads for at this time (0 when calm).</summary>
        public float TargetWeight(float time) => _state switch
        {
            DangerState.Critical => Mathf.Lerp(criticalWeight.x, criticalWeight.y, 0.5f + 0.5f * Mathf.Sin(time * pulseSpeed * Mathf.PI * 2f)),
            DangerState.Failed => failedWeight,
            _ => 0f,
        };

        void Update()
        {
            var blend = 1f - Mathf.Exp(-blendSpeed * Time.unscaledDeltaTime);
            _volume.weight = Mathf.Lerp(_volume.weight, TargetWeight(Time.unscaledTime), blend);
        }

        internal void SetFlowForTests(MonoBehaviour levelFlow) => flow = levelFlow;
    }
}
