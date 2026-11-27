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
            if (__instance.GetComponent<MinionIdentity>() != null && __instance.GetAmounts().Get("Bladder") != null)
                __instance.gameObject.AddOrGet<BladderAdjustment>();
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
