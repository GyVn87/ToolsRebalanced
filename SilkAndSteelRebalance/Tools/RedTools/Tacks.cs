using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Tacks {
        private const int baseDamage = 2;
        private const float damageMultiplier = 0.8f;

        [HarmonyPatch(typeof(DamageEnemies), nameof(DamageEnemies.OnEnable))]
        [HarmonyPostfix]
        private static void ChangeStats(DamageEnemies __instance) {
            if (__instance != null) {
                ToolItem toolData = __instance.RepresentingTool;
                if (toolData != null && toolData.name == "Tack") {
                    __instance.damageDealt = baseDamage;
                    __instance.damageMultiplier = damageMultiplier;
                }
            }
        }
    }
}
