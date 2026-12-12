using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// Generates the two sandstorm overlay textures (DesertSandstorm) at start, so the storm needs no image files:
    ///   Haze  = tileable fractal value noise in the alpha channel (white RGB, the RawImage colour tints it);
    ///   Edges = a radial vignette: clear (alpha 0) in the middle, solid (alpha 1) towards the edges and corners.
    /// Value noise: random values on an integer grid, smoothly interpolated in between. Wrapping the grid
    /// coordinates every `period` cells makes the texture repeat without a seam, so it can scroll forever.
    /// </summary>
    public static class SandstormTextures
    {
        /// <summary>Tileable noise texture (size x size), `cells` grid cells across the first octave, 3 octaves.</summary>
        public static Texture2D Haze(int size, int seed, int cells = 4)
        {
            var texture = NewTexture(size, "Sandstorm Haze", TextureWrapMode.Repeat);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                float u = x / (float)size, v = y / (float)size;
                // Fractal sum: each octave has twice the detail and half the weight.
                float sum = 0f, weight = 0f, amplitude = 1f;
                for (var octave = 0; octave < 3; octave++)
                {
                    var period = cells << octave;
                    sum += amplitude * PeriodicNoise(u * period, v * period, period, seed + octave);
                    weight += amplitude;
                    amplitude *= 0.5f;
                }
                // Never fully transparent: a thin veil everywhere, thicker clouds where the noise is high.
                var alpha = Mathf.Lerp(0.35f, 1f, Mathf.SmoothStep(0f, 1f, sum / weight));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        /// <summary>Radial vignette: alpha 0 within `clear`, 1 beyond `solid` (distance from the middle, 1 = edge centre).</summary>
        public static Texture2D Edges(int size, float clear = 0.45f, float solid = 1.25f)
        {
            var texture = NewTexture(size, "Sandstorm Edges", TextureWrapMode.Clamp);
            var pixels = new Color32[size * size];
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var alpha = EdgeAlpha((x + 0.5f) / size, (y + 0.5f) / size, clear, solid);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        /// <summary>Vignette alpha at a UV position (0..1 each).</summary>
        internal static float EdgeAlpha(float u, float v, float clear, float solid)
        {
            var distance = new Vector2(u - 0.5f, v - 0.5f).magnitude * 2f;
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(clear, solid, distance));
        }

        /// <summary>Smooth value noise in 0..1 that repeats every `period` units in x and y.</summary>
        internal static float PeriodicNoise(float x, float y, int period, int seed)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            float fx = x - x0, fy = y - y0;
            // Smoothstep weights: no visible grid lines where cells meet.
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Lattice(x0, y0, period, seed), b = Lattice(x0 + 1, y0, period, seed);
            float c = Lattice(x0, y0 + 1, period, seed), d = Lattice(x0 + 1, y0 + 1, period, seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        // Random value of a grid point; coordinates wrap at the period, which makes the noise tile.
        static float Lattice(int x, int y, int period, int seed)
        {
            x = ((x % period) + period) % period;
            y = ((y % period) + period) % period;
            unchecked
            {
                var h = (uint)(x * 374761393 + y * 668265263 + seed * 144665);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }

        static Texture2D NewTexture(int size, string name, TextureWrapMode wrap) =>
            new(size, size, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = wrap,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave,
            };
    }
}
