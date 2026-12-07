using System.Collections.Generic;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatTargetSelector
    {
        public static ICombatant SelectTarget(
            ICombatant attacker,
            IReadOnlyList<ICombatant> combatants)
        {
            if (attacker == null || combatants == null)
                return null;

            if (!attacker.IsInitialized || attacker.IsDead)
                return null;

            // 1. 도발 대상 확인
            ICombatant tauntTarget =
                CombatTauntSystem.GetTauntTarget(
                    attacker,
                    combatants);

            if (tauntTarget != null)
                return tauntTarget;

            // 2. 기존 공격 대상 확인
            ICombatant currentTarget =
                FindCurrentTarget(attacker, combatants);

            if (currentTarget != null)
                return currentTarget;

            // 3. 새로운 공격 대상 탐색
            ICombatant newTarget =
                CombatTargetFinder.FindNearestEnemy(
                    attacker,
                    combatants);

            attacker.CombatState.CurrentTargetId =
                newTarget?.Id;

            return newTarget;
        }

        private static ICombatant FindCurrentTarget(
            ICombatant attacker,
            IReadOnlyList<ICombatant> combatants)
        {
            string currentTargetId =
                attacker.CombatState.CurrentTargetId;

            if (string.IsNullOrEmpty(currentTargetId))
                return null;

            foreach (ICombatant candidate in combatants)
            {
                if (candidate == null)
                    continue;

                if (candidate == attacker)
                    continue;

                if (!candidate.IsInitialized)
                    continue;

                if (candidate.Team == attacker.Team)
                    continue;

                if (candidate.IsDead)
                    continue;

                if (candidate.Id == currentTargetId)
                    return candidate;
            }

            return null;
        }
    }
}