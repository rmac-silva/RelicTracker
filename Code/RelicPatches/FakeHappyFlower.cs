    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using HarmonyLib;
    using MegaCrit.Sts2.Core.Combat;
    using MegaCrit.Sts2.Core.Entities.Creatures;
    using MegaCrit.Sts2.Core.Models.Relics;

    [HarmonyPatch]
    public static class FakeHappyFlowerPatch
    {
        private static readonly Type? TargetType = AccessTools.TypeByName("FakeHappyFlower");

        private static readonly FieldInfo? TurnsSeenField = TargetType != null
            ? AccessTools.Field(TargetType, "_turnsSeen")
            : null;

        static MethodBase? TargetMethod()
        {
            if (TargetType == null)
                return null;

            return AccessTools.Method(
                TargetType,
                nameof(FakeHappyFlower.AfterSideTurnStart),
                new[] { typeof(CombatSide), typeof(IReadOnlyList<Creature>), typeof(ICombatState) }
            );
        }

        static void Postfix(
            FakeHappyFlower __instance,
            CombatSide side,
            IReadOnlyList<Creature>? participants,
            ICombatState? combatState)
        {
            if (TargetType == null || !TargetType.IsInstanceOfType(__instance))
                return;

            if (CombatManager.Instance == null || !CombatManager.Instance.IsInProgress)
                return;

            var ownerCreature = __instance.Owner?.Creature;
            if (ownerCreature == null || participants == null)
                return;

            if (participants.Contains(ownerCreature))
            {
                if (TurnsSeenField?.GetValue(__instance) is int turnsSeen && turnsSeen == 0)
                {
                    RelicStatCache.RecordCustomStat(
                        __instance.Id.Entry,
                        new List<int> { __instance.DynamicVars.Energy.IntValue }
                    );
                }
            }
        }
    }