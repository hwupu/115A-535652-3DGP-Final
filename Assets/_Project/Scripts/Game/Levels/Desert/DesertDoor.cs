using System;
using System.Collections;
using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// L2 automatic door (#75): a stone arch with a wooden grid. Open() slides the grid by openOffset (default: down
    /// into the ground) over openSeconds with an ease-in-out curve, then switches the blocking colliders off so the
    /// path is free. Opens once; Retry reloads the level.
    /// The grid is the "gate" child of the Kenney wall-gate model; the stone arch stays where it is.
    /// </summary>
    public class DesertDoor : MonoBehaviour
    {
        [Tooltip("The part that moves: the wooden grid (child \"gate\" of the wall-gate model).")]
        [SerializeField] Transform movingPart;
        [Tooltip("How far the grid moves when opening (m, world space). Negative Y = sinks into the ground.")]
        [SerializeField] Vector3 openOffset = new(0f, -4.5f, 0f);
        [Tooltip("Seconds the opening takes.")]
        [SerializeField] float openSeconds = 1.5f;
        [Tooltip("Colliders that block the way while closed; switched off once the door is open.")]
        [SerializeField] Collider[] blockers = Array.Empty<Collider>();
        [Tooltip("Optional: a sound played when the door starts to open.")]
        [SerializeField] AudioClip openSound;
        [Tooltip("Open sound volume (0..1), times the game's SFX volume.")]
        [SerializeField, Range(0f, 1f)] float openVolume = 1f;
        [Tooltip("Full volume within this distance of the door (m); fades out linearly to Sound Max Distance.")]
        [SerializeField] float soundMinDistance = 25f;
        [Tooltip("Silent beyond this distance (m).")]
        [SerializeField] float soundMaxDistance = 80f;

        bool _opening;

        public bool IsOpen { get; private set; }
        public event Action Opened;

        /// <summary>Opens the door (once). Also in the Inspector's ⋮ menu, for testing in Play mode.</summary>
        [ContextMenu("Open")]
        public void Open()
        {
            if (_opening || IsOpen || !isActiveAndEnabled)
                return;
            _opening = true;
            DesertAudio.Play(openSound, transform.position, openVolume, soundMinDistance, soundMaxDistance);
            StartCoroutine(Opening());
        }

        IEnumerator Opening()
        {
            if (movingPart != null)
            {
                var from = movingPart.position;
                var to = from + openOffset;
                for (var t = 0f; t < openSeconds; t += Time.deltaTime)
                {
                    // SmoothStep: starts slowly, speeds up, slows down at the end (no sudden jolt).
                    movingPart.position = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / openSeconds));
                    yield return null;
                }
                movingPart.position = to;
            }

            foreach (var blocker in blockers)
                if (blocker != null)
                    blocker.enabled = false;
            IsOpen = true;
            _opening = false;
            Opened?.Invoke();
        }

        internal void SetForTests(Transform part, Collider[] blocking, float seconds)
        {
            movingPart = part;
            blockers = blocking;
            openSeconds = seconds;
        }
    }
}
