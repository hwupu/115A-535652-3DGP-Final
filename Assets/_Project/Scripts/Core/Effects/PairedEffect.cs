using UnityEngine;

namespace Project3DGP.Core.Effects
{
    /// <summary>
    /// Emits a particle burst and a sound together using existing scene components.
    /// Author the particles in World simulation space with automatic emission disabled:
    /// moving this emitter then leaves earlier bursts where they happened.
    /// </summary>
    [DisallowMultipleComponent]
    public class PairedEffect : MonoBehaviour
    {
        [SerializeField] ParticleSystem particles;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip clip;
        [SerializeField, Min(1)] int particleCount = 12;
        [SerializeField, Range(0f, 1f)] float volume = 0.65f;

        public int PlayCount { get; private set; }

        /// <summary>
        /// Returns false without playing either part when a required reference is unavailable.
        /// Emit adds to the existing particles; it does not clear the previous burst.
        /// </summary>
        public bool PlayAt(Vector3 position)
        {
            if (!isActiveAndEnabled || particles == null || audioSource == null || clip == null ||
                !particles.gameObject.activeInHierarchy || !audioSource.isActiveAndEnabled ||
                particles.main.simulationSpace != ParticleSystemSimulationSpace.World || particleCount < 1)
                return false;

            particles.transform.position = position;
            audioSource.transform.position = position;
            if (!particles.isPlaying)
                particles.Play(false);
            particles.Emit(particleCount);
            audioSource.PlayOneShot(clip, volume);
            PlayCount++;
            return true;
        }

        public void StopAndClear()
        {
            if (particles != null)
                particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (audioSource != null)
                audioSource.Stop();
            PlayCount = 0;
        }
    }
}
