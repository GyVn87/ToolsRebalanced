using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class ThreefoldPin {
        private const int baseDamage = 4;
        private const float damageMultiplier = 0.6f;

        [HarmonyPatch(typeof(ToolPin), nameof(ToolPin.Start))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(ToolPin __instance, DamageEnemies ___damageEnemies, ref int ___initialDamage) {
            if (__instance != null && __instance.GetName().StartsWith("Tool TriPin")) {
                ___damageEnemies.damageDealt = baseDamage;
                ___damageEnemies.damageMultiplier = damageMultiplier;
                ___initialDamage = baseDamage;
            }
        }
    }
}
