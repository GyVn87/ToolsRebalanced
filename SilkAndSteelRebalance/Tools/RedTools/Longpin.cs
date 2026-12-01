using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Longpin {
        private const int baseDamage = 7;
        private const float damageMultiplier = 1.1f;
        private const int baseCapacity = 8;

        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.BaseStorageAmount), MethodType.Getter)]
        [HarmonyPostfix]
        private static void ChangeBaseCapacity(ToolItem __instance, ref int __result) {
            if (__instance != null && __instance.name == "Harpoon")
                __result = baseCapacity;
        }

        [HarmonyPatch(typeof(ToolPin), nameof(ToolPin.Start))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(ToolPin __instance, DamageEnemies ___damageEnemies, ref int ___initialDamage) {
            if (__instance != null && __instance.GetName().StartsWith("Fisherpin")) {
                ___damageEnemies.damageDealt = baseDamage;
                ___damageEnemies.damageMultiplier = damageMultiplier;
                ___initialDamage = baseDamage;
            }
        }
    }
}
