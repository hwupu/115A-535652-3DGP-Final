using Project3DGP.Core.Movement;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Explore;
using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>L3 opts into surface inertia only while the exploration camera lets the player walk.</summary>
    public sealed class LakePlayerIceMotion : CharacterSurfaceMotion
    {
        [SerializeField] PlayerModeController playerModes;
        [SerializeField] CameraRig cameraRig;

        protected override bool MovementAllowed => playerModes != null && playerModes.Mode == PlayerMode.Walking &&
            cameraRig != null && (cameraRig.View == CameraView.ThirdPerson || cameraRig.View == CameraView.FirstPerson);
    }
}
