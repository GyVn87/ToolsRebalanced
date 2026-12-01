using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal static class Cogfly {
        private const int baseDamage = 3;
        private const float damageMultiplier = 0.75f;
        private const int hp = 5;

        [HarmonyPatch(typeof(ClockworkHatchling), nameof(ClockworkHatchling.OnEnable))]
        [HarmonyPostfix]
        private static void ChangeCogflyHP(ClockworkHatchling __instance, ref int ___hp) {
            if (__instance != null) 
                ___hp = hp;
        }

        [HarmonyPatch(typeof(DamageEnemies), nameof(DamageEnemies.OnEnable))]
        [HarmonyPostfix]
        private static void ChangeCogflyDamage(DamageEnemies __instance) {
            if (__instance != null && __instance.GetComponentInParent<ClockworkHatchling>() != null) {
                __instance.damageDealt = baseDamage;
                __instance.damageMultiplier = damageMultiplier;
            }
        }
    }
}
