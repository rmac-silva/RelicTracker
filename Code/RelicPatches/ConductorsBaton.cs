using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

[HarmonyPatch(typeof(ConductorsBaton), nameof(ConductorsBaton.AfterCardPlayed))]
public static class ConductorsBatonPatch
{
    private static readonly System.Reflection.FieldInfo TriggeredThisTurnField = AccessTools.Field(
        typeof(ConductorsBaton),
        "_triggeredThisTurn"
    );

    static void Postfix(ConductorsBaton __instance, bool __state)
    {
        bool triggeredThisTurn = (bool)TriggeredThisTurnField.GetValue(__instance);
        if (!__state && triggeredThisTurn)
        {
            RelicStatCache.RecordCustomStat(
                __instance.Id.Entry,
                new List<int> { 1, 0 } // Placeholder: replace with the custom value to track.
            );
        }
    }
}

// [HarmonyPatch(typeof(ConductorsBatonPower), nameof(ConductorsBatonPower.ModifyDamageMultiplicative))]
// public static class ConductorsBatonPowerPatch
// {
//     static void Postfix(ConductorsBatonPower __instance, Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay, ref decimal __result)
//     {
//         if (target != __instance.Owner)
// 		{
// 			return;
// 		}
// 		if (!props.IsPoweredAttack())
// 		{
// 			return;
// 		}
//         var damagePrevented = amount - (amount * __instance.DynamicVars["DamageDecrease"].BaseValue);
//         RelicStatCache.RecordCustomStat(
//             "CONDUCTORS_BATON",
//             new List<int> { 0, (int)damagePrevented }
//         );
//     }
// }