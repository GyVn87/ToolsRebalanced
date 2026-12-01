using HarmonyLib;
using ToolsRebalanced.Utils;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Tacks {
        private const int baseDamage = 1;
        private const float damageMultiplier = 2.6f;
        private const int baseCapacity = 6;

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

        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.BaseStorageAmount), MethodType.Getter)]
        [HarmonyPostfix]
        private static void ChangeBaseCapacity(ToolItem __instance, ref int __result) {
            if (__instance != null && __instance.name == "Tack")
                __result = baseCapacity;
        }
    }
}
