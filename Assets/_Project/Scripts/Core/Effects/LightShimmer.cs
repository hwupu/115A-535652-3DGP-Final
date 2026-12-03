using UnityEngine;

namespace Project3DGP.Core.Effects
{
    /// <summary>
    /// Makes a light shimmer, like sunlight bouncing off water or a flame: its intensity and colour drift smoothly
    /// (Perlin noise, so no flicker steps) around the values it starts with. Put it on a Light.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class LightShimmer : MonoBehaviour
    {
        [Tooltip("How far the intensity drifts, as a fraction of the start intensity (0.3 = +-30%).")]
        [SerializeField, Range(0f, 1f)] float intensityAmount = 0.3f;
        [Tooltip("Optional second colour the light drifts toward (alpha = how far).")]
        [SerializeField] Color shimmerColor = new(1f, 1f, 1f, 0f);
        [Tooltip("Drifts per second (higher = faster ripples).")]
        [SerializeField] float speed = 1.5f;

        Light _light;
        float _baseIntensity, _seed;
        Color _baseColor;

        void Awake()
        {
            _light = GetComponent<Light>();
            _baseIntensity = _light.intensity;
            _baseColor = _light.color;
            _seed = Random.value * 100f;
        }

        void Update()
        {
            var t = Time.time * speed;
            var n = Mathf.PerlinNoise(_seed, t) * 2f - 1f;   // -1..1
            _light.intensity = _baseIntensity * (1f + intensityAmount * n);
            var c = Mathf.PerlinNoise(_seed + 37f, t * 0.7f);
            _light.color = Color.Lerp(_baseColor, shimmerColor, c * shimmerColor.a);
        }
    }
}
