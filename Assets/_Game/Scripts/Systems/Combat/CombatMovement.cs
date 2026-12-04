using UnityEngine;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatMovement
    {
        private const float RangeTolerance = 0.0001f;

        public static float GetDistance(
            ICombatant attacker,
            ICombatant target)
        {
            Vector3 offset =
                target.Transform.position -
                attacker.Transform.position;

            offset.y = 0f;

            return offset.magnitude;
        }

        public static bool IsInRange(
            ICombatant attacker,
            ICombatant target,
            float attackRange)
        {
            return GetDistance(attacker, target)
                <= attackRange + RangeTolerance;
        }

        public static void MoveTowards(
            ICombatant attacker,
            ICombatant target,
            float attackRange,
            float deltaTime)
        {
            if (attacker == null || target == null)
                return;

            if (!attacker.IsInitialized || !target.IsInitialized)
                return;

            if (attacker.IsDead || target.IsDead)
                return;

            if (attacker.Team == target.Team)
                return;

            if (attackRange <= 0f || deltaTime <= 0f)
                return;

            float movementSpeed =
                attacker.Stats.MovementSpeed;

            if (movementSpeed <= 0f)
                return;

            Vector3 currentPosition =
                attacker.Transform.position;

            Vector3 targetPosition =
                target.Transform.position;

            targetPosition.y = currentPosition.y;

            Vector3 offset =
                targetPosition - currentPosition;

            float distance = offset.magnitude;

            if (distance <= attackRange + RangeTolerance)
                return;

            float movementDistance = Mathf.Min(
                movementSpeed * deltaTime,
                distance - attackRange);

            Vector3 direction = offset.normalized;

            attacker.Transform.position =
                currentPosition + direction * movementDistance;
        }
    }
}