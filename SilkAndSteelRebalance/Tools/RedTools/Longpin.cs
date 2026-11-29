using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Longpin {
        private const int baseDamage = 7;

        [HarmonyPatch(typeof(ToolPin), nameof(ToolPin.Start))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(ToolPin __instance, DamageEnemies ___damageEnemies, ref int ___initialDamage) {
            if (__instance != null && __instance.GetName().StartsWith("Fisherpin")) {
                ___damageEnemies.damageDealt = baseDamage;
                ___initialDamage = baseDamage;
            }
        }
    }
}
