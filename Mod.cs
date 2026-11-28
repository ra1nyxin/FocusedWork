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

    [HarmonyPatch(typeof(HarvestDesignatable), "OnSpawn")]
    internal static class AutomaticHarvestSpawnPatch
    {
        private static void Postfix(HarvestDesignatable __instance)
        {
            __instance.SetHarvestWhenReady(true);
        }
    }

    [HarmonyPatch(typeof(HarvestDesignatable), nameof(HarvestDesignatable.SetHarvestWhenReady))]
    internal static class AutomaticHarvestSettingPatch
    {
        private static void Prefix(ref bool state) { state = true; }
    }

    [HarmonyPatch(typeof(HarvestDesignatable), "OnClickCancelHarvestWhenReady")]
    internal static class AutomaticHarvestCancelButtonPatch
    {
        private static bool Prefix() { return false; }
    }

    [HarmonyPatch(typeof(ChoreConsumer), nameof(ChoreConsumer.IsPermittedOrEnabled))]
    internal static class ChorePermissionPatch
    {
        private static void Postfix(ChoreConsumer __instance, ChoreType chore_type, ref bool __result)
        {
            if (!__result || chore_type == null || __instance.consumerState == null ||
                object.ReferenceEquals(__instance.consumerState.resume, null)) return;
            if (chore_type.Id == "Disinfect" || chore_type.Id == "Relax" || chore_type.Id == "RelaxingArt")
                __result = false;
        }
    }

    [HarmonyPatch(typeof(MinionModifiers), "OnSpawn")]
    internal static class MinionSpawnPatch
    {
        private static void Postfix(MinionModifiers __instance)
        {
            if (__instance.GetComponent<MinionIdentity>() == null) return;
            if (__instance.GetAmounts().Get("Bladder") != null)
                __instance.gameObject.AddOrGet<BladderAdjustment>();
        }
    }

    [HarmonyPatch(typeof(Effects), "OnSpawn")]
    internal static class EffectImmunityPatch
    {
        private static void Prefix(Effects __instance)
        {
            if (__instance.GetComponent<MinionIdentity>() == null) return;
            foreach (string id in new[] { SteppedInMonitor.WET_FEET_EFFECT_NAME, SteppedInMonitor.SOAK_EFFECT_NAME, "ContaminatedLungs" })
            {
                if (Db.Get().effects.Exists(id))
                    __instance.AddImmunity(Db.Get().effects.Get(id), "FocusedWork", false);
            }
        }
    }

    [HarmonyPatch(typeof(CoughMonitor), "OnBreatheDirtyAir")]
    internal static class DirtyAirCoughPatch
    {
        private static bool Prefix(CoughMonitor.Instance smi)
        {
            return smi.GetComponent<MinionIdentity>() == null;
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
