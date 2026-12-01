using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal class Pimpillo {
        private const int baseDamage = 12;
        private const int baseCapacity = 5;

        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.BaseStorageAmount), MethodType.Getter)]
        [HarmonyPostfix]
        private static void ChangeBaseCapacity(ToolItem __instance, ref int __result) {
            if (__instance != null && __instance.name == "Pimpilo")
                __result = baseCapacity;
        }

        [HarmonyPatch(typeof(DamageEnemies), nameof(DamageEnemies.OnEnable))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(DamageEnemies __instance) {
            if (__instance != null) {
                ToolItem toolData = __instance.RepresentingTool;
                if (toolData != null && toolData.name == "Pimpilo")
                    __instance.damageDealt = baseDamage;
            }
        }
    }
}
