using Project3DGP.Game.Session;
using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// One-shot sounds of the L2 objects (key, door, banner, golem). Unlike AudioSource.PlayClipAtPoint, it follows the
    /// game's SFX volume setting and uses a linear rolloff: full volume within minDistance, silent beyond maxDistance
    /// (PlayClipAtPoint's logarithmic default makes a sound 15 m away play at about 7 %).
    /// A temporary object with an AudioSource plays the clip and removes itself when done.
    /// </summary>
    public static class DesertAudio
    {
        public static void Play(AudioClip clip, Vector3 position, float volume = 1f, float minDistance = 15f, float maxDistance = 60f)
        {
            if (clip == null)
                return;
            var go = new GameObject("OneShot_" + clip.name);
            go.transform.position = position;
            var source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.spatialBlend = 1f;   // 3D: comes from the object
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = minDistance;
            source.maxDistance = Mathf.Max(minDistance + 0.1f, maxDistance);
            var sfx = GameSession.Instance != null ? GameSession.Instance.Data.Settings.SfxVolume : 1f;
            source.volume = Mathf.Clamp01(volume) * sfx;
            source.Play();
            Object.Destroy(go, clip.length + 0.1f);
        }

        /// <summary>A 2D one-shot: same volume wherever the camera is (e.g. the win fanfare). Follows the SFX setting.</summary>
        public static void Play2D(AudioClip clip, float volume = 1f)
        {
            if (clip == null)
                return;
            var go = new GameObject("OneShot2D_" + clip.name);
            var source = go.AddComponent<AudioSource>();
            source.clip = clip;
            source.spatialBlend = 0f;
            var sfx = GameSession.Instance != null ? GameSession.Instance.Data.Settings.SfxVolume : 1f;
            source.volume = Mathf.Clamp01(volume) * sfx;
            source.Play();
            Object.Destroy(go, clip.length + 0.1f);
        }
    }
}
