using HarmonyLib;
using System.Reflection;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Curvesickle {
        private const int baseDamage = 6;
        private const int baseCapacity = 8;
        private static readonly float[] damagePenalty = { 1f, 0.4f, 0.2f, 0.2f, 0.2f };

        private static readonly FieldInfo damageMultPerHitInfo = AccessTools.Field(typeof(DamageEnemies), "damageMultPerHit");

        [HarmonyPatch(typeof(ToolItem), nameof(ToolItem.BaseStorageAmount), MethodType.Getter)]
        [HarmonyPostfix]
        private static void ChangeBaseCapacity(ToolItem __instance, ref int __result) {
            if (__instance != null && __instance.name == "Curve Claws Upgraded")
                __result = baseCapacity;
        }

        [HarmonyPatch(typeof(ToolBoomerang), nameof(ToolBoomerang.Start))]
        [HarmonyPostfix]
        private static void ChangeBaseDamage(ToolBoomerang __instance, DamageEnemies ___damager, ref int ___initialDamage) {
            if (__instance != null && __instance.GetName().StartsWith("Curve Claw Upgraded")) {
                ___damager.damageDealt = baseDamage;
                damageMultPerHitInfo.SetValue(___damager, damagePenalty);
                ___initialDamage = baseDamage;
            }
        }
    }
}
