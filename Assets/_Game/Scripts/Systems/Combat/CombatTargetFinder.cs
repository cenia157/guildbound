using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatTargetFinder
    {
        public static ICombatant FindNearestEnemy(
            ICombatant attacker,
            IReadOnlyList<ICombatant> combatants)
        {
            if (attacker == null)
                throw new ArgumentNullException(
                    nameof(attacker));

            if (combatants == null)
                throw new ArgumentNullException(
                    nameof(combatants));

            if (!attacker.IsInitialized || attacker.IsDead)
                return null;

            ICombatant nearestEnemy = null;

            float nearestDistance = float.PositiveInfinity;

            Vector3 attackerPosition =
                attacker.Transform.position;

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

                Vector3 offset =
                    candidate.Transform.position
                    - attackerPosition;

                offset.y = 0f;

                float distance = offset.sqrMagnitude;

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = candidate;
                }
            }

            return nearestEnemy;
        }
    }
}