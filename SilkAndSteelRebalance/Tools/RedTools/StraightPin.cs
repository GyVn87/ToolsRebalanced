using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal class StraightPin {
        private const int baseDamage = 5;
        private const float damageMultiplier = 0.8f;
        private const int baseCapacity = 13;

        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.BaseStorageAmount), MethodType.Getter)]
        [HarmonyPostfix]
        private static void ChangeBaseCapacity(ToolItem __instance, ref int __result) {
            if (__instance != null && __instance.name == "Straight Pin")
                __result = baseCapacity;
        }

        [HarmonyPatch(typeof(ToolPin), nameof(ToolPin.Start))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(ToolPin __instance, DamageEnemies ___damageEnemies, ref int ___initialDamage) {
            if (__instance != null && __instance.GetName().StartsWith("Tool Pin")) {
                ___damageEnemies.damageDealt = baseDamage;
                ___damageEnemies.damageMultiplier = damageMultiplier;
                ___initialDamage = baseDamage;
            }
        }
    }
}
