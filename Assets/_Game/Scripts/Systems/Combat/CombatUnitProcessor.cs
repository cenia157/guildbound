
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatUnitProcessor
    {
        public static void Tick(
            ICombatant combatant,
            IReadOnlyList<ICombatant> combatants,
            float deltaTime)
        {
            if (combatant == null || combatants == null)
                return;

            if (!combatant.IsInitialized)
                return;

            // 도발 상태 및 지속 시간 갱신
            CombatTauntSystem.Tick(
                combatant,
                deltaTime);

            if (combatant.IsDead)
                return;

            float attackRange =
                combatant.Stats.AttackRange;

            if (deltaTime <= 0f || attackRange <= 0f)
                return;

            CombatAttackTimer.Tick(
                combatant.CombatState,
                deltaTime);

            ICombatant target =
                CombatTargetSelector.SelectTarget(
                    combatant,
                    combatants);

            if (target == null)
                return;

            CombatFacing.FaceTarget(
                combatant,
                target);

            if (!CombatMovement.IsInRange(
                combatant,
                target,
                attackRange))
            {
                CombatMovement.MoveTowards(
                    combatant,
                    target,
                    attackRange,
                    deltaTime);

                return;
            }

            if (!CombatAttackTimer.CanAttack(
                combatant.Stats,
                combatant.CombatState))
                return;

            ExecuteAttack(combatant, target);
        }

        private static void ExecuteAttack(
            ICombatant attacker,
            ICombatant target)
        {
            // 공격자의 기본 공격 유형 확인
            DamageType damageType =
                attacker.Stats.BasicAttackDamageType;

            // 공격 유형에 따른 데미지 계산
            CombatDamageResult result =
                CombatDamageCalculator.Calculate(
                    attacker.Stats,
                    target.Stats,
                    damageType);

            float appliedDamage =
                CombatDamageHandler.ApplyDamage(
                    target.CombatState,
                    result);

            CombatAttackTimer.ResetCooldown(
                attacker.Stats,
                attacker.CombatState);

            Debug.Log(
                $"[Combat Attack] " +
                $"{attacker.Name} -> {target.Name}\n" +
                $"Damage Type: {damageType}\n" +
                $"Damage: {result.Damage:F2}\n" +
                $"Applied Damage: {appliedDamage:F2}\n" +
                $"Critical: {result.IsCritical}\n" +
                $"Evaded: {result.IsEvaded}\n" +
                $"Target HP: " +
                $"{target.CombatState.CurrentHealth:F2}/" +
                $"{target.Stats.MaxHealth:F2}");

            if (target.IsDead)
            {
                Debug.Log(
                    $"[Combat Death] {target.Name}");
            }
        }
    }
}
