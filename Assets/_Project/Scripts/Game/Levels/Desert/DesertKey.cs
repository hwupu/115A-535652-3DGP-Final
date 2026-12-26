using System;
using Project3DGP.Core.Movement;
using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// L2 key (#75): floats high above the hot plate, spinning and bobbing. When the hamster touches it (the hot plate
    /// launches it up there), the key is collected: it disappears, plays its optional effect and sound, and opens
    /// the door it is linked to.
    /// The collider is a trigger, so the hamster passes through it instead of bumping its head. Only the player counts
    /// (something with a CharacterWalker), so the golf ball can't collect the key.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class DesertKey : MonoBehaviour
    {
        [Tooltip("The door this key opens.")]
        [SerializeField] DesertDoor door;
        [Tooltip("Turning speed around the vertical axis (degrees per second).")]
        [SerializeField] float spinSpeed = 90f;
        [Tooltip("Up-and-down float (m).")]
        [SerializeField] float bobHeight = 0.25f;
        [Tooltip("Up-and-down cycles per second.")]
        [SerializeField] float bobFrequency = 0.5f;
        [Tooltip("Optional: a particle effect placed at the key, played when collected.")]
        [SerializeField] ParticleSystem collectEffect;
        [Tooltip("Optional: a sound played when collected.")]
        [SerializeField] AudioClip collectSound;

        Vector3 _home;
        float _timeOffset;

        public bool IsCollected { get; private set; }
        public event Action Collected;

        void Reset() => GetComponent<Collider>().isTrigger = true;

        void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            _home = transform.position;
        }

        void Update()
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            transform.position = _home + Vector3.up * (bobHeight * Mathf.Sin(2f * Mathf.PI * bobFrequency * (Time.time + _timeOffset)));
        }

        void OnTriggerEnter(Collider other)
        {
            if (IsCollected || other.GetComponentInParent<CharacterWalker>() == null)
                return;
            Collect();
        }

        /// <summary>Collects the key (also from the Inspector's ⋮ menu, for testing in Play mode).</summary>
        [ContextMenu("Collect")]
        public void Collect()
        {
            if (IsCollected)
                return;
            IsCollected = true;

            if (collectEffect != null)
            {
                collectEffect.transform.SetParent(null, true);   // keep playing after the key is hidden
                collectEffect.Play();
            }
            DesertAudio.Play(collectSound, transform.position);

            gameObject.SetActive(false);
            if (door != null)
                door.Open();
            Collected?.Invoke();
        }

        internal void SetForTests(DesertDoor linkedDoor) => door = linkedDoor;

        internal void Capture(Session.LevelSnapshot saved)
        {
            saved.KeyCollected = IsCollected;
            saved.KeyRotation = transform.rotation;
            saved.KeyPosition = transform.position;
        }

        internal void Restore(Session.LevelSnapshot saved)
        {
            IsCollected = saved.KeyCollected;
            _timeOffset = saved.WeatherTime - Time.time;
            transform.SetPositionAndRotation(saved.KeyPosition, saved.KeyRotation);
            if (IsCollected) gameObject.SetActive(false);
        }
    }
}
