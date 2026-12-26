using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// L2 sandstorm (#32): the visual escalation of the danger timer. It only changes what the player sees; wind,
    /// ball and hamster are untouched. Normal = clear sky. Warning = a sand haze that thickens while the time runs
    /// down. Critical = thicker still, up to a full storm when the time is up.
    ///
    /// One strength value (0 = clear, 1 = full storm) drives two layers:
    ///   - scene fog (RenderSettings, linear): far things fade into sand colour first, near things stay readable;
    ///     only cameras tagged MainCamera see it, so the minimap and the character stages stay clear;
    ///   - screen haze: two RawImages on their own canvas below the HUD, drifting sand noise over the whole view
    ///     and a sand vignette that closes in from the edges. Their textures are generated at start (SandstormTextures).
    ///
    /// The strength comes from the remaining time inside each stage band of the level's DangerConfig
    /// (Warning band = WarningBelow..CriticalBelow seconds, Critical band = CriticalBelow..0), so the fog grows
    /// smoothly instead of jumping at a stage change. Without a config it ramps with the time spent in the stage.
    /// The scene's own fog settings are restored when this component is disabled.
    /// Setup: Magic > Level > Desert: Add Sandstorm.
    /// </summary>
    public class DesertSandstorm : MonoBehaviour
    {
        [Tooltip("The level's ILevelFlow (LevelManager). Empty = the first one in the scene at Start.")]
        [SerializeField] MonoBehaviour flow;
        [Tooltip("The level's DangerConfig (stage thresholds). Empty = strength ramps with the time spent in each stage.")]
        [SerializeField] DangerConfig config;

        [Header("Strength (0 = clear, 1 = full storm)")]
        [Tooltip("Strength when Warning starts / when it ends.")]
        [SerializeField] Vector2 warningStrength = new(0.2f, 0.55f);
        [Tooltip("Strength when Critical starts / when the time runs out.")]
        [SerializeField] Vector2 criticalStrength = new(0.65f, 1f);
        [Tooltip("Strength once the time is up.")]
        [SerializeField, Range(0f, 1f)] float failedStrength = 1f;
        [Tooltip("Without a config: seconds from a stage's first strength to its last.")]
        [SerializeField] float rampSeconds = 40f;
        [Tooltip("How fast the visible storm follows the target (1/s). Low = the storm rolls in slowly.")]
        [SerializeField] float blendSpeed = 0.8f;

        [Header("Scene fog (linear, main camera only)")]
        [SerializeField] Color fogColor = new(0.84f, 0.71f, 0.5f);
        [Tooltip("Fog start / end distance (m) at the lightest haze.")]
        [SerializeField] Vector2 lightFog = new(40f, 220f);
        [Tooltip("Fog start / end distance (m) in the full storm.")]
        [SerializeField] Vector2 stormFog = new(0f, 20f);

        [Header("Screen haze")]
        [Tooltip("Full-screen drifting sand (RawImage). Empty texture = generated noise.")]
        [SerializeField] RawImage haze;
        [Tooltip("Sand vignette at the screen edges (RawImage). Empty texture = generated vignette.")]
        [SerializeField] RawImage edges;
        [SerializeField] Color hazeColor = new(0.86f, 0.74f, 0.55f);
        [SerializeField, Range(0f, 1f)] float hazeMaxAlpha = 0.45f;
        [SerializeField, Range(0f, 1f)] float edgesMaxAlpha = 0.9f;
        [Tooltip("How many noise tiles fit on the screen (x, y).")]
        [SerializeField] Vector2 hazeTiling = new(1.6f, 0.9f);
        [Tooltip("Haze drift speed (tiles per second). Matches the wind blowing across the course.")]
        [SerializeField] Vector2 hazeDrift = new(0.05f, 0.008f);
        [Tooltip("Vignette zoom in the full storm: above 1 the clear centre shrinks.")]
        [SerializeField] float edgesZoom = 1.8f;

        IDangerTimer _danger;
        DangerState _state;
        float _stageTime;
        float _strength;
        float _timeOffset;
        bool _fogApplied;
        SavedFog _sceneFog;
        Texture2D _hazeTexture, _edgesTexture;

        /// <summary>The visible strength now (0..1).</summary>
        public float Strength => _strength;

        void Awake()
        {
            if (haze != null && haze.texture == null)
                haze.texture = _hazeTexture = SandstormTextures.Haze(256, seed: 7);
            if (edges != null && edges.texture == null)
                edges.texture = _edgesTexture = SandstormTextures.Edges(256);
            ApplyStrength(0f, 0f);
        }

        void Start()
        {
            _danger = LevelFlowFinder.Find(flow)?.Danger;
            if (_danger == null)
                Debug.LogWarning("[Sandstorm] No level flow with a danger timer in the scene: the sky stays clear.", this);
            else
                _state = _danger.State;
        }

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
        }

        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            ApplyStrength(0f, 0f);   // gives the scene its own fog back
        }

        void OnDestroy()
        {
            if (_hazeTexture != null) Destroy(_hazeTexture);
            if (_edgesTexture != null) Destroy(_edgesTexture);
        }

        void Update()
        {
            var target = 0f;
            if (_danger != null)
            {
                if (_danger.State != _state)
                {
                    _state = _danger.State;
                    _stageTime = 0f;
                }
                if (_danger.IsRunning)
                    _stageTime += Time.deltaTime;   // stops while the ball flies, like the timer
                target = StrengthFor(_state, CurrentBandProgress(), warningStrength, criticalStrength, failedStrength);
            }

            // Exponential smoothing: frame-rate independent, eases into the target.
            var blend = 1f - Mathf.Exp(-blendSpeed * Time.deltaTime);
            _strength = Mathf.Abs(target - _strength) < 0.001f ? target : Mathf.Lerp(_strength, target, blend);
            ApplyStrength(_strength, Time.time + _timeOffset);
        }

        // 0 = the current stage just started, 1 = its end.
        float CurrentBandProgress()
        {
            if (config == null)
                return rampSeconds > 0f ? Mathf.Clamp01(_stageTime / rampSeconds) : 1f;
            return _state == DangerState.Critical
                ? BandProgress(_danger.RemainingSeconds, config.CriticalBelowSeconds, 0f)
                : BandProgress(_danger.RemainingSeconds, config.WarningBelowSeconds, config.CriticalBelowSeconds);
        }

        /// <summary>How far the remaining time is through a stage band (top = when it starts, bottom = when it ends): 0..1.</summary>
        public static float BandProgress(float remaining, float top, float bottom) =>
            top > bottom ? Mathf.Clamp01((top - remaining) / (top - bottom)) : 1f;

        /// <summary>Target storm strength for a danger stage and its band progress (0..1).</summary>
        public static float StrengthFor(DangerState state, float band01, Vector2 warning, Vector2 critical, float failed) => state switch
        {
            DangerState.Warning => Mathf.Lerp(warning.x, warning.y, band01),
            DangerState.Critical => Mathf.Lerp(critical.x, critical.y, band01),
            DangerState.Failed => failed,
            _ => 0f,
        };

        /// <summary>Fog end distance for a strength: geometric, so each step of strength cuts the view by the same ratio.</summary>
        public static float FogEnd(float strength, float lightEnd, float stormEnd) =>
            lightEnd <= 0f || stormEnd <= 0f ? Mathf.Lerp(lightEnd, stormEnd, strength)
                : lightEnd * Mathf.Pow(stormEnd / lightEnd, Mathf.Clamp01(strength));

        /// <summary>Shows the storm at this strength (Update calls it; tests call it directly).</summary>
        internal void ApplyStrength(float strength, float time)
        {
            var on = strength > 0.002f;
            if (on)
            {
                if (!_fogApplied)
                {
                    _sceneFog = SavedFog.Capture();
                    _fogApplied = true;
                }
                RenderSettings.fog = true;
                RenderSettings.fogMode = FogMode.Linear;
                RenderSettings.fogColor = fogColor;
                RenderSettings.fogStartDistance = Mathf.Lerp(lightFog.x, stormFog.x, strength);
                RenderSettings.fogEndDistance = FogEnd(strength, lightFog.y, stormFog.y);
            }
            else if (_fogApplied)
            {
                _sceneFog.Restore();
                _fogApplied = false;
            }

            if (haze != null)
            {
                haze.enabled = on;
                haze.color = WithAlpha(hazeColor, strength * hazeMaxAlpha);
                haze.uvRect = new Rect(hazeDrift * time, hazeTiling);
            }
            if (edges != null)
            {
                edges.enabled = on;
                edges.color = WithAlpha(hazeColor, strength * edgesMaxAlpha);
                // Zooming out of a clamped vignette texture: the clear middle covers less of the screen.
                var zoom = Mathf.Lerp(1f, edgesZoom, strength);
                edges.uvRect = new Rect(0.5f - zoom * 0.5f, 0.5f - zoom * 0.5f, zoom, zoom);
            }
        }

        static Color WithAlpha(Color color, float alpha) => new(color.r, color.g, color.b, Mathf.Clamp01(alpha));

        // Fog for the main camera only: the minimap and the character stage cameras render without it.
        void OnBeginCamera(ScriptableRenderContext context, Camera cam)
        {
            if (_fogApplied && !cam.CompareTag("MainCamera"))
                RenderSettings.fog = false;
        }

        void OnEndCamera(ScriptableRenderContext context, Camera cam)
        {
            if (_fogApplied)
                RenderSettings.fog = true;
        }

        internal void SetForTests(RawImage hazeImage, RawImage edgesImage)
        {
            haze = hazeImage;
            edges = edgesImage;
        }

        /// <summary>The scene's own fog settings, to put back when the storm ends.</summary>
        struct SavedFog
        {
            bool _fog;
            FogMode _mode;
            Color _color;
            float _start, _end, _density;

            public static SavedFog Capture() => new()
            {
                _fog = RenderSettings.fog,
                _mode = RenderSettings.fogMode,
                _color = RenderSettings.fogColor,
                _start = RenderSettings.fogStartDistance,
                _end = RenderSettings.fogEndDistance,
                _density = RenderSettings.fogDensity,
            };

            public void Restore()
            {
                RenderSettings.fog = _fog;
                RenderSettings.fogMode = _mode;
                RenderSettings.fogColor = _color;
                RenderSettings.fogStartDistance = _start;
                RenderSettings.fogEndDistance = _end;
                RenderSettings.fogDensity = _density;
            }
        }

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.StormTime = _stageTime;
            saved.StormStrength = _strength;
            saved.WeatherTime = Time.time + _timeOffset;
        }

        internal void Restore(Session.LevelSnapshot saved)
        {
            _state = _danger.State;
            _stageTime = saved.StormTime;
            _strength = saved.StormStrength;
            _timeOffset = saved.WeatherTime - Time.time;
            ApplyStrength(_strength, saved.WeatherTime);
        }
    }
}
