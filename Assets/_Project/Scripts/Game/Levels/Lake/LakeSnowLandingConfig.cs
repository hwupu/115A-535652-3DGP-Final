using UnityEngine;

namespace Project3DGP.Game.Levels.Lake
{
    /// <summary>L3's editable snow catch/contact and particle settings; does not change the shared ball's rest rules.</summary>
    [CreateAssetMenu(menuName = "Project3DGP/Lake/Snow Landing Config")]
    public sealed class LakeSnowLandingConfig : ScriptableObject
    {
        [Range(0.1f, 1f), Tooltip("Minimum upward contact normal. Snow sides do not catch the ball.")]
        [SerializeField] float minUpNormal = 0.65f;
        [Min(1), Tooltip("Particles emitted once when the ball is caught by snow.")]
        [SerializeField] int puffCount = 24;
        [Range(0f, 0.05f), Tooltip("Near-contact tolerance for persistent support checks (metres).")]
        [SerializeField] float contactTolerance = 0.015f;

        internal float MinUpNormal => Mathf.Clamp(minUpNormal, 0.1f, 1f);
        internal int PuffCount => Mathf.Clamp(puffCount, 1, 96);
        internal float ContactTolerance => Mathf.Clamp(contactTolerance, 0f, 0.05f);
    }
}
