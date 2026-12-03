using Project3DGP.Game.Session;
using UnityEditor;

namespace Project3DGP.EditorTools
{
    /// <summary>
    /// Magic > Game > Apply Shot Skills (#158). Turns the two placeholder skills of Set Up Leveling (#70) into the
    /// real ones (PO 2026-12-04: the agent picked them):
    ///   Settings/Skills/SkillA (Lv 3)  Steady Paws: the power marker runs 1.5x slower (Control)
    ///   Settings/Skills/SkillB (Lv 5)  Eagle Eye:   the aim cone is half as wide (Accuracy)
    /// Only a skill still named "Skill A" / "Skill B" is changed, so a skill someone has already renamed or tuned is
    /// left alone. The asset names stay SkillA / SkillB: saves store unlocked skills by asset name.
    /// Run Set Up Leveling first if the skill assets don't exist.
    /// </summary>
    public static class ShotSkillsMenu
    {
        [MenuItem(MagicMenuUtil.Root + "Game/Apply Shot Skills", priority = MagicMenuUtil.GamePriority + 19)]
        static void Apply()
        {
            Define(LevelingMenu.SkillAPath, "Skill A", "Steady Paws",
                "Your paws are steady: the power marker moves 1.5x slower, so it is easier to stop it where you want.",
                markerCycleScale: 1.5f, aimConeScale: 1f);
            Define(LevelingMenu.SkillBPath, "Skill B", "Eagle Eye",
                "You see the line: the aim cone is half as wide, so the ball goes closer to where you aim.",
                markerCycleScale: 1f, aimConeScale: 0.5f);
            AssetDatabase.SaveAssets();
        }

        static void Define(string path, string placeholderName, string displayName, string description,
            float markerCycleScale, float aimConeScale)
        {
            var skill = AssetDatabase.LoadAssetAtPath<SkillProfile>(path);
            if (skill == null)
            {
                MagicMenuUtil.Log($"Missing {path}: run Magic > Game > Set Up Leveling first.");
                return;
            }
            if (skill.DisplayName != placeholderName)
            {
                MagicMenuUtil.Log($"Skipped {path}: already \"{skill.DisplayName}\".");
                return;
            }
            skill.DisplayName = displayName;
            skill.Description = description;
            skill.MarkerCycleScale = markerCycleScale;
            skill.AimConeScale = aimConeScale;
            EditorUtility.SetDirty(skill);
            MagicMenuUtil.Log($"{path}: {displayName} (marker cycle x{markerCycleScale}, aim cone x{aimConeScale}).");
        }
    }
}
