using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;


[HarmonyPatch(typeof(VelvetChoker), nameof(VelvetChoker.ModifyMaxEnergy))]
public static class VelvetChokerEnergyPatch
{
    private static int _lastCombatId = -1;
    private static int roundCounter = -1;

    static void Postfix(VelvetChoker __instance, Player player, decimal amount)
    {
        if (player != __instance.Owner)
        {
            return;
        }

        if (
            CombatManager.Instance == null
            || !CombatManager.Instance.IsInProgress
            || __instance.Owner?.Creature?.CombatState == null
        ) {return;}
        
        if (CombatStartManager.IsNewCombat(ref _lastCombatId))
        {
            roundCounter = -1; // Reset for the new fight
            _lastCombatId = CombatStartManager._currentCombatId;

        }
        
        if(player.Creature.CombatState.RoundNumber != roundCounter)
        {
            roundCounter = player.Creature.CombatState.RoundNumber;
            RelicStatCache.RecordCustomStat(
            __instance.Id.Entry,
            new List<int> { __instance.DynamicVars.Energy.IntValue, 0 }
        );
        }

    }
}

[HarmonyPatch(typeof(VelvetChoker), nameof(VelvetChoker.ShouldPlay))]
public static class VelvetChokerRegretPatch
{
    private static int roundCounter = -1;
    private static int _lastCombatId = -1;
    
    private static readonly MethodInfo ShouldPreventCardPlayGetter =
    AccessTools.PropertyGetter(typeof(VelvetChoker), "ShouldPreventCardPlay")
    ?? throw new MissingMemberException(
        typeof(VelvetChoker).FullName,
        "ShouldPreventCardPlay"
    );

    static void Postfix(VelvetChoker __instance, CardModel card, AutoPlayType _)
    {
        if (card.Owner != __instance.Owner)
		{
			return;
		}

        if (
            CombatManager.Instance == null
            || !CombatManager.Instance.IsInProgress
            || __instance.Owner?.Creature?.CombatState == null
        ){return;}
        
        if (CombatStartManager.IsNewCombat(ref _lastCombatId))
        {
            roundCounter = -1; // Reset for the new fight
        }

        bool shouldPreventCardPlay =
            (bool)ShouldPreventCardPlayGetter.Invoke(__instance, null)!;
        
        if(shouldPreventCardPlay && roundCounter != __instance.Owner.Creature.CombatState.RoundNumber)
        {
            roundCounter = __instance.Owner.Creature.CombatState.RoundNumber;
            RelicStatCache.RecordCustomStat(
            __instance.Id.Entry,
            new List<int> { 0, 1 }
        );
        }
        

    }
}