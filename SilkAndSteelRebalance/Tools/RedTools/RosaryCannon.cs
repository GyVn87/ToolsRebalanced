using HarmonyLib;

namespace ToolsRebalanced.Tools.RedTools {
    [HarmonyPatch]
    internal class RosaryCannon {
        private const int baseDamage = 2;
        private const float damageMultiplier = 0.6f;
        private const float spawnChance = 0.2f;

        [HarmonyPatch(typeof(SimpleProjectile), nameof(SimpleProjectile.Awake))]
        [HarmonyPostfix]
        private static void ChangeStat(SimpleProjectile __instance, DamageEnemies ___damager) {
            if (__instance != null && __instance.GetName().StartsWith("Geo Small Projectile")) {
                __instance.randomDamageRange = new(baseDamage, baseDamage);
                __instance.spawnChance = spawnChance;
                ___damager.damageMultiplier = damageMultiplier;
            }
        }
    }
}
