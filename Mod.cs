using HarmonyLib;
using KMod;
using Klei.AI;
using TUNING;

namespace FocusedWork
{
    public sealed class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            UnityEngine.Debug.Log("[FocusedWork] Loaded.");
        }
    }

    [HarmonyPatch(typeof(ChoreConsumer), nameof(ChoreConsumer.IsPermittedOrEnabled))]
    internal static class ChorePermissionPatch
    {
        private static void Postfix(ChoreConsumer __instance, ChoreType chore_type, ref bool __result)
        {
            if (!__result || chore_type == null || __instance.GetComponent<MinionIdentity>() == null) return;
            var types = Db.Get().ChoreTypes;
            if (chore_type == types.Disinfect || chore_type == types.Relax || chore_type == types.RelaxingArt)
                __result = false;
        }
    }

    [HarmonyPatch(typeof(MinionModifiers), "OnSpawn")]
    internal static class MinionSpawnPatch
    {
        private static void Postfix(MinionModifiers __instance)
        {
            if (__instance.GetComponent<MinionIdentity>() == null) return;
            Effects effects = __instance.GetComponent<Effects>();
            if (effects != null)
            {
                effects.Remove(SteppedInMonitor.WET_FEET_EFFECT_NAME);
                effects.Remove(SteppedInMonitor.SOAK_EFFECT_NAME);
            }
            if (__instance.GetAmounts().Get("Bladder") != null)
                __instance.gameObject.AddOrGet<BladderAdjustment>();
        }
    }

    [HarmonyPatch(typeof(SteppedInMonitor.Instance), nameof(SteppedInMonitor.Instance.IsEffectAllowed))]
    internal static class WetEffectPatch
    {
        private static void Postfix(SteppedInMonitor.Instance __instance, string effectName, ref bool __result)
        {
            if (__result && (effectName == SteppedInMonitor.WET_FEET_EFFECT_NAME || effectName == SteppedInMonitor.SOAK_EFFECT_NAME)
                && __instance.GetComponent<MinionIdentity>() != null)
                __result = false;
        }
    }

    internal sealed class BladderAdjustment : KMonoBehaviour
    {
        private AttributeModifier adjustment;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            adjustment = new AttributeModifier(Db.Get().Amounts.Bladder.deltaAttribute.Id,
                -DUPLICANTSTATS.GetStatsFor(MinionConfig.MODEL).BaseStats.BLADDER_INCREASE_PER_SECOND * 0.5f,
                "FocusedWork");
            this.GetAttributes().Add(adjustment);
        }

        protected override void OnCleanUp()
        {
            if (adjustment != null) this.GetAttributes().Remove(adjustment);
            base.OnCleanUp();
        }
    }
}
