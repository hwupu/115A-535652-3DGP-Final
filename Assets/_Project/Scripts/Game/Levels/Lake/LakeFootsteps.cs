using Project3DGP.Game.Effects;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Levels.Lake
{
    [DisallowMultipleComponent, RequireComponent(typeof(CharacterController))]
    public sealed class LakeFootsteps : MonoBehaviour, IFootstepSelector
    {
        [SerializeField] LakeBallSnow surfaces;
        [SerializeField] SoundCue ice = new() { Volume = 0.22f, PitchJitter = 0.09f };
        [SerializeField] SoundCue snow = new() { Volume = 0.14f, PitchJitter = 0.08f };
        CharacterController _controller;

        void Awake() => _controller = GetComponent<CharacterController>();

        public SoundCue SelectFootstep()
        {
            if (!isActiveAndEnabled || surfaces == null || !_controller.enabled || !_controller.isGrounded)
                return null;

            // Probe once per step. The first solid support hides ice under a raised snow bank.
            var bounds = _controller.bounds;
            if (!gameObject.scene.GetPhysicsScene().Raycast(bounds.center, Vector3.down, out var hit,
                    bounds.extents.y + _controller.skinWidth + 0.12f, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return null;
            if (surfaces.IsSnow(hit.collider)) return snow;
            return surfaces.IsIce(hit.collider) ? ice : null;
        }
    }
}
