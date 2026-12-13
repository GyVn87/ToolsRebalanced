using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Silksong.FsmUtil;

namespace ToolsRebalanced.Tools.YellowTools {
    [HarmonyPatch]
    internal static class Scuttlebrace {
        private static float dashSpeed = 42f;
        private static float scuttleSpeed = 16.5f;
        private static float buffedScuttleSpeed = 21.5f;

        [HarmonyPatch(typeof(HeroController), nameof(HeroController.Awake))]
        [HarmonyPostfix]
        private static void HeroController_StartPostfix(HeroController __instance, PlayMakerFSM ___toolEventTarget) {
            if (___toolEventTarget == null) {
                Utils.Log.Error("toolEventTarget is null");
                return;
            }

            FsmState scuttleStartState = FsmUtil.MustGetState(___toolEventTarget, "Scuttle Start");
            SetVelocityByLossyScale? setVelocityAction = FsmUtil.GetFirstActionOfType<SetVelocityByLossyScale>(scuttleStartState);
            if (setVelocityAction is null) { Utils.Log.Error("Not found Action: SetVelocityByLossyScale"); return; }
            setVelocityAction.SpeedX.Value = dashSpeed;

            FsmState scuttleGroundState = FsmUtil.MustGetState(___toolEventTarget, "Scuttle Ground");
            ConvertDoubleBoolToFloat? convertAction = FsmUtil.GetFirstActionOfType<ConvertDoubleBoolToFloat>(scuttleGroundState);
            if (convertAction is null) { Utils.Log.Error("Not found Action: ConvertDoubleBoolToFloat"); return; }
            convertAction.bothFalseValue.Value = scuttleSpeed;
            convertAction.oneTrueValue.Value = buffedScuttleSpeed;
        }
    }
}
