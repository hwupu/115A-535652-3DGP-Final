using System.Collections.Generic;
using Project3DGP.Game.Effects;
using Project3DGP.Game.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>Close-up played only after the level has failed. The solid course stays intact for the last shot.</summary>
    public sealed class LakeBreakthrough : MonoBehaviour
    {
        [SerializeField] GolferAvatar golfer;
        [SerializeField] Canvas hud;
        [SerializeField] Transform[] slabs;
        [SerializeField] Renderer water;
        [SerializeField] ParticleSystem splash;
        [SerializeField] SoundCue splashSound;

        const float FallStart = 1.02f;
        const float Impact = FallStart + 0.3f; // 0.44 m from the surface at normal gravity.
        static readonly int RippleTime = Shader.PropertyToID("_RippleTime");
        MaterialPropertyBlock _waves;
        readonly List<(Renderer renderer, int layer, ShadowCastingMode shadow)> _originals = new();
        Pose[] _homes;
        Pose _stance;
        Camera _camera;
        int _mask;
        float _fov;
        bool _hudVisible, _splashed;

        internal void Begin(Camera view)
        {
            _camera = view;
            _waves ??= new MaterialPropertyBlock();
            _mask = view.cullingMask;
            _fov = view.fieldOfView;
            _stance = new Pose(golfer.transform.position, golfer.transform.rotation);
            transform.SetPositionAndRotation(_stance.position, _stance.rotation);
            _hudVisible = hud.enabled;
            hud.enabled = false;
            // Restrict the shot to the breakaway ice and the actual golfer. This also works next to
            // a tall obstacle, on the bridge, and in first person where the rig hides the model.
            view.cullingMask = 1 << gameObject.layer;
            foreach (var part in golfer.GetComponentsInChildren<Renderer>(true))
            {
                if (part.gameObject.layer == LayerMask.NameToLayer("Minimap")) continue;
                _originals.Add((part, part.gameObject.layer, part.shadowCastingMode));
                part.gameObject.layer = gameObject.layer;
                if (part.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
                    part.shadowCastingMode = ShadowCastingMode.On;
            }

            _homes = new Pose[slabs.Length];
            for (var i = 0; i < slabs.Length; i++)
                _homes[i] = new Pose(slabs[i].localPosition, slabs[i].localRotation);
            _splashed = false;
            gameObject.SetActive(true);
            GameplaySounds.PlayExtra(LakeSounds.Fracture, _stance.position);
            Frame(0f);
        }

        internal void Frame(float seconds)
        {
            var t = Mathf.Min(seconds, 3f);
            var split = Mathf.SmoothStep(0f, 1f, t / 0.7f);
            for (var i = 0; i < slabs.Length; i++)
            {
                var home = _homes[i];
                var delay = (i * 7 % 11) * 0.024f;
                var tip = Mathf.SmoothStep(0f, 1f, (t - 0.6f - delay) / 0.84f);
                var angle = -(53f + (i * 13 % 28)) * tip;
                var lift = Mathf.Sin(tip * Mathf.PI) * 0.16f - 0.16f * tip;
                var slide = home.position.normalized * (0.075f * split + 0.06f * tip);
                slabs[i].SetLocalPositionAndRotation(home.position + slide + Vector3.up * lift,
                    home.rotation * Quaternion.Euler(angle, 0f, (i % 2 == 0 ? 1f : -1f) * tip * 9f));
            }

            var fall = Mathf.Max(0f, t - FallStart);
            var drop = Mathf.Min(3.2f, 4.905f * fall * fall);
            var tilt = Mathf.SmoothStep(0f, 1f, (t - 0.76f) / 0.86f);
            golfer.transform.SetPositionAndRotation(_stance.position + Vector3.down * drop,
                _stance.rotation * Quaternion.Euler(-18f * tilt, 0f, -12f * tilt));

            if (!_splashed && t >= Impact)
            {
                _splashed = true;
                splash.Play();
                GameplaySounds.Play(splashSound, splash.transform.position);
            }
            _waves.SetFloat(RippleTime, t - Impact);
            water.SetPropertyBlock(_waves);

            // Pull up as the plates tilt, then follow the fall and hold on the expanding rings.
            var rise = Mathf.SmoothStep(0f, 1f, (t - 0.16f) / 1.75f);
            var retreat = Mathf.SmoothStep(0f, 1f, t / 2.7f);
            var shake = 0.042f * Mathf.Exp(-5f * t) + 0.075f * Mathf.Exp(-9f * Mathf.Abs(t - Impact));
            var aim = _stance.position + Vector3.up * (0.59f - Mathf.Min(0.94f, drop * 0.56f));
            var offset = Quaternion.Euler(0f, 26f - 44f * retreat, 0f) * new Vector3(0f, 2.25f + 2.51f * rise, 2.95f - 1.36f * rise);
            var tremor = new Vector3(Mathf.Sin(84f * t), Mathf.Sin(63f * t), 0f) * shake;
            _camera.fieldOfView = 40f + 9f * retreat;
            _camera.transform.SetPositionAndRotation(aim + _stance.rotation * (offset + tremor),
                _stance.rotation * Quaternion.LookRotation(-offset));
        }

        void OnDisable()
        {
            if (_homes == null) return;
            if (_camera != null)
            {
                _camera.cullingMask = _mask;
                _camera.fieldOfView = _fov;
            }
            if (hud != null) hud.enabled = _hudVisible;
            if (golfer != null) golfer.transform.SetPositionAndRotation(_stance.position, _stance.rotation);
            foreach (var (part, layer, shadow) in _originals)
            {
                if (part == null) continue;
                part.gameObject.layer = layer;
                part.shadowCastingMode = shadow;
            }
            _originals.Clear();
            for (var i = 0; i < slabs.Length; i++)
                if (slabs[i] != null) slabs[i].SetLocalPositionAndRotation(_homes[i].position, _homes[i].rotation);
            _homes = null;
        }
    }
}
