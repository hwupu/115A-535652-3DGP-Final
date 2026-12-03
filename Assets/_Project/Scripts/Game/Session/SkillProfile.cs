using UnityEngine;

namespace Project3DGP.Game.Session
{
    /// <summary>
    /// A shot skill unlocked by leveling (#70, #158). Unlocks are listed on the GameSession prefab (Unlocks). Once
    /// unlocked, a skill scales the current club's stats for every shot (ShotController):
    ///   Steady Paws (Lv 3)  MarkerCycleScale 1.5: the power marker runs 1.5x slower, so the timing is easier (Control)
    ///   Eagle Eye   (Lv 5)  AimConeScale 0.5: the aim cone is half as wide, so the shot is more accurate (Accuracy)
    /// Several unlocked skills multiply. 1 = no effect.
    /// </summary>
    [CreateAssetMenu(menuName = "Project3DGP/Skill Profile", fileName = "Skill")]
    public class SkillProfile : ScriptableObject
    {
        public string DisplayName = "Skill";
        [TextArea] public string Description;
        [Tooltip("Control: multiplies the club's MarkerCycleSeconds. 1.5 = the power marker runs 1.5x slower.")]
        [Min(0.1f)] public float MarkerCycleScale = 1f;
        [Tooltip("Accuracy: multiplies the club's AimConeDegrees. 0.5 = the aim cone is half as wide.")]
        [Range(0.1f, 1f)] public float AimConeScale = 1f;
    }
}
