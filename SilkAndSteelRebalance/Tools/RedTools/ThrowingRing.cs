using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal class ThrowingRing {
        private const int baseDamage = 5;

        [HarmonyPatch(typeof(ToolRing), nameof(ToolRing.Start))]
        [HarmonyPostfix]
        private static void ChangeStats(ToolRing __instance, DamageEnemies ___damageEnemies) {
            if (__instance != null) {
                ___damageEnemies.damageDealt = baseDamage;
            }
        }
    }
}
