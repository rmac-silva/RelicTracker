using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.ValueProps;

/*
- Author - HunterHesi (Modified)
*/
[HarmonyPatch(typeof(ThornsPower), nameof(ThornsPower.BeforeDamageReceived))]
public static class BronzeScalesThornsPatch
{
    static void Prefix(
        ThornsPower __instance,
        PlayerChoiceContext choiceContext,
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (__instance?.Owner?.Player == null)
            return;

        if (target != __instance.Owner || dealer == null || !props.IsPoweredAttack())
            return;

        var bronzeScales = __instance.Owner.Player.Relics.FirstOrDefault(r => r is BronzeScales);
        if (bronzeScales == null)
            return;

        int countedDamage = Math.Min(__instance.Amount, 3);

        RelicStatCache.RecordCustomStat(
            "BRONZE_SCALES",
            new List<int> { countedDamage }
        );
    }
}