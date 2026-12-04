using System;
using UnityEngine;
using Guildbound.Core.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatAttackTimer
    {
        public static float GetAttackInterval(
            float attackSpeed)
        {
            if (attackSpeed <= 0f)
                return float.PositiveInfinity;

            return 1f / attackSpeed;
        }

        public static bool CanAttack(
            CombatStats stats,
            CombatState state)
        {
            if (stats == null || state == null)
                return false;

            if (state.IsDead)
                return false;

            if (stats.AttackSpeed <= 0f)
                return false;

            return state.AttackCooldown <= 0f;
        }

        public static void Tick(
            CombatState state,
            float deltaTime)
        {
            if (state == null)
                throw new ArgumentNullException(
                    nameof(state));

            if (state.IsDead || deltaTime <= 0f)
                return;

            state.AttackCooldown = Mathf.Max(
                0f,
                state.AttackCooldown - deltaTime);
        }

        public static void ResetCooldown(
            CombatStats stats,
            CombatState state)
        {
            if (!CanAttack(stats, state))
                return;

            state.AttackCooldown =
                GetAttackInterval(stats.AttackSpeed);
        }
    }
}