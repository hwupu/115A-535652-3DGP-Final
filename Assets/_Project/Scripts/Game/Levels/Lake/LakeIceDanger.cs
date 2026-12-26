using System;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Effects;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>
    /// L3's authored ice escalation (#33). Owns only its assigned crack renderers, surface materials and
    /// rescue-route sections. The timer owns failure; LevelManager owns Retry (reload the authored scene).
    /// No scene objects or materials are created at runtime.
    /// </summary>
    [DefaultExecutionOrder(200)] // Frame the fall after the normal gameplay camera's LateUpdate.
    [DisallowMultipleComponent]
    public sealed class LakeIceDanger : MonoBehaviour
    {
        [SerializeField] DangerManager danger;
        [Tooltip("Non-colliding crack segments, in their reveal order. Author them with renderers disabled.")]
        [SerializeField] Renderer[] crackSegments = Array.Empty<Renderer>();
        [Tooltip("Main fissures ordered spatially from the tee toward the cup.")]
        [SerializeField] LineRenderer[] earlyCracks = Array.Empty<LineRenderer>();
        [SerializeField] ParticleSystem crackChips;
        const float HairlineStartSeconds = 10f;
        [Min(0f), Tooltip("Seconds to animate a full-budget jump. Smaller jumps take proportionally less time.")]
        [SerializeField] float crackSpreadSeconds = 3f;
        [Tooltip("Only these solid surface colliders change friction at Critical. Keep the final shot lane clear.")]
        [SerializeField] Collider[] slipperySurfaces = Array.Empty<Collider>();
        [SerializeField] PhysicsMaterial criticalSurface;
        [Tooltip("Non-colliding outlines on the slippery patches, hidden until Critical.")]
        [SerializeField] Renderer[] criticalOutlines = Array.Empty<Renderer>();
        [Tooltip("Main camera for the time-up close-up.")]
        [SerializeField] Camera collapseCamera;
        [SerializeField] LakeBreakthrough breakthrough;
        [Tooltip("Authored rescue-route sections to drop at Failed. Never assign the cup, switch or main Ground.")]
        [SerializeField] Transform[] rescueRouteSections = Array.Empty<Transform>();
        [SerializeField] Vector3 collapseOffset = new(0f, -2f, 0f);
        [SerializeField] Collider[] rescueRouteColliders = Array.Empty<Collider>();

        bool[] _crackVisibility;
        LakeCrackSpread _spread;
        float _progress;
        bool[] _outlineVisibility;
        PhysicsMaterial[] _surfaceMaterials;
        Vector3[] _routePositions;
        bool[] _routeSolidity;
        float _warningSeconds;
        bool _captured;
        bool _showCollapse;
        float _collapseTime;
        Pose _previousView;

        public DangerState State { get; private set; }

        void OnEnable()
        {
            Capture();
            if (danger == null)
            {
                Debug.LogError("[Lake] Ice danger needs this scene's DangerManager. Run Magic > Level > Lake: Set Up Ice Danger.", this);
                return;
            }
            danger.StateChanged += OnDangerChanged;
            OnDangerChanged(danger.State);
        }

        void OnDisable()
        {
            if (danger != null)
                danger.StateChanged -= OnDangerChanged;
            Restore();
            _captured = false;
        }

        void Capture()
        {
            _crackVisibility = new bool[crackSegments.Length];
            for (var i = 0; i < crackSegments.Length; i++)
                if (crackSegments[i] != null)
                    _crackVisibility[i] = crackSegments[i].enabled;
            _spread = new LakeCrackSpread(crackSegments, earlyCracks);
            _outlineVisibility = new bool[criticalOutlines.Length];
            for (var i = 0; i < criticalOutlines.Length; i++)
                if (criticalOutlines[i] != null)
                    _outlineVisibility[i] = criticalOutlines[i].enabled;
            _surfaceMaterials = new PhysicsMaterial[slipperySurfaces.Length];
            for (var i = 0; i < slipperySurfaces.Length; i++)
                if (slipperySurfaces[i] != null)
                    _surfaceMaterials[i] = slipperySurfaces[i].sharedMaterial;
            _routePositions = new Vector3[rescueRouteSections.Length];
            for (var i = 0; i < rescueRouteSections.Length; i++)
                if (rescueRouteSections[i] != null)
                    _routePositions[i] = rescueRouteSections[i].localPosition;
            _routeSolidity = new bool[rescueRouteColliders.Length];
            for (var i = 0; i < rescueRouteColliders.Length; i++)
                if (rescueRouteColliders[i] != null)
                    _routeSolidity[i] = rescueRouteColliders[i].enabled;
            _captured = true;
        }

        void Restore()
        {
            if (!_captured)
                return;
            if (_showCollapse && collapseCamera != null)
                collapseCamera.transform.SetPositionAndRotation(_previousView.position, _previousView.rotation);
            if (_showCollapse && breakthrough != null)
                breakthrough.gameObject.SetActive(false);
            _showCollapse = false;
            _progress = 0f;
            _spread.Restore();
            if (crackChips != null)
                crackChips.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            for (var i = 0; i < criticalOutlines.Length; i++)
                if (criticalOutlines[i] != null)
                    criticalOutlines[i].enabled = _outlineVisibility[i];
            for (var i = 0; i < crackSegments.Length; i++)
                if (crackSegments[i] != null)
                    crackSegments[i].enabled = _crackVisibility[i];
            for (var i = 0; i < slipperySurfaces.Length; i++)
                if (slipperySurfaces[i] != null)
                    slipperySurfaces[i].sharedMaterial = _surfaceMaterials[i];
            for (var i = 0; i < rescueRouteSections.Length; i++)
                if (rescueRouteSections[i] != null)
                    rescueRouteSections[i].localPosition = _routePositions[i];
            for (var i = 0; i < rescueRouteColliders.Length; i++)
                if (rescueRouteColliders[i] != null)
                    rescueRouteColliders[i].enabled = _routeSolidity[i];
        }

        void OnDangerChanged(DangerState state)
        {
            State = state;
            _warningSeconds = 0f;
            if (state == DangerState.Normal)
            {
                Restore();
                return;
            }
            // Stage changes never restart the growing tips or instantly complete the network.
            RevealPlainCracks(state == DangerState.Warning ? 1 : crackSegments.Length);
            if (state >= DangerState.Critical && criticalSurface != null)
            {
                foreach (var surface in slipperySurfaces)
                    if (surface != null && !surface.isTrigger)
                        surface.sharedMaterial = criticalSurface;
                foreach (var outline in criticalOutlines)
                    if (outline != null)
                        outline.enabled = true;
            }
            if (state != DangerState.Failed)
                return;
            foreach (var surface in rescueRouteColliders)
                if (surface != null)
                    surface.enabled = false;

            if (collapseCamera == null || breakthrough == null)
            {
                DropDeck(1f);
                return;
            }
            _previousView = new Pose(collapseCamera.transform.position, collapseCamera.transform.rotation);
            _collapseTime = 0f;
            _showCollapse = true;
            breakthrough.Begin(collapseCamera);
        }

        void LateUpdate()
        {
            if (!_showCollapse) return;
            // Match LevelMenus' realtime delay, even if gameplay time is stopped.
            _collapseTime += Time.unscaledDeltaTime;
            var fall = Mathf.Clamp01((_collapseTime - 0.4f) / 0.7f);
            DropDeck(fall * fall);
            if (collapseCamera != null && breakthrough != null && breakthrough.isActiveAndEnabled)
                breakthrough.Frame(_collapseTime);
        }

        void DropDeck(float fraction)
        {
            for (var i = 0; i < rescueRouteSections.Length; i++)
                if (rescueRouteSections[i] != null)
                    rescueRouteSections[i].localPosition = _routePositions[i] + collapseOffset * fraction;
        }

        void Update() => Tick(Time.deltaTime);

        internal void Tick(float seconds)
        {
            if (!_captured || danger == null || !float.IsFinite(seconds) || seconds <= 0f) return;
            var spent = danger.SpentSeconds;
            if (spent < HairlineStartSeconds && _progress > 0f)
                Restore(); // ResetDanger can refill the budget without a state transition.
            if (!danger.IsRunning) return;

            // A shot advances the destination, not the tip. Catch up smoothly after the ball lands.
            var target = Mathf.InverseLerp(HairlineStartSeconds, spent + danger.RemainingSeconds, spent);
            if (target != _progress)
            {
                var starting = _progress == 0f;
                _progress = crackSpreadSeconds > 0f
                    ? Mathf.MoveTowards(_progress, target, seconds / crackSpreadSeconds) : target;
                _spread.Draw(_progress, crackChips);
                // Sound the first visible fissure, not every growing tip or shot-cost jump.
                if (starting && earlyCracks.Length > 0 && earlyCracks[0] != null && earlyCracks[0].enabled)
                    GameplaySounds.PlayExtra(LakeSounds.Fracture, earlyCracks[0].transform.position);
            }

            if (State != DangerState.Warning || _warningSeconds >= crackSpreadSeconds) return;
            _warningSeconds += seconds;
            var fraction = Mathf.Clamp01(_warningSeconds / crackSpreadSeconds);
            RevealPlainCracks(1 + Mathf.FloorToInt(fraction * Mathf.Max(0, crackSegments.Length - 1)));
        }

        // Custom renderers without the fracture shader keep their authored Warning reveal.
        void RevealPlainCracks(int count)
        {
            for (var i = 0; i < count && i < crackSegments.Length; i++)
                if (crackSegments[i] != null && !LakeCrackSpread.Supports(crackSegments[i]))
                    crackSegments[i].enabled = true;
        }

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.CrackProgress = _progress;
            saved.WarningSeconds = _warningSeconds;
        }

        internal void RestoreAttempt(Session.LevelSnapshot saved)
        {
            _progress = saved.CrackProgress;
            _warningSeconds = saved.WarningSeconds;
            _spread.Draw(_progress, null);
            if (State == DangerState.Warning && crackSpreadSeconds > 0f)
                RevealPlainCracks(1 + Mathf.FloorToInt(Mathf.Clamp01(_warningSeconds / crackSpreadSeconds)
                    * Mathf.Max(0, crackSegments.Length - 1)));
        }
    }
}
