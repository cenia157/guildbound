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
            float attackRange,
            float deltaTime)
        {
            if (combatant == null || combatants == null)
                return;

            if (!combatant.IsInitialized || combatant.IsDead)
                return;

            if (deltaTime <= 0f || attackRange <= 0f)
                return;

            // 1. 공격 쿨타임 갱신
            CombatAttackTimer.Tick(
                combatant.CombatState,
                deltaTime);

            // 2. 공격 대상 탐색
            ICombatant target =
                CombatTargetFinder.FindNearestEnemy(
                    combatant,
                    combatants);

            if (target == null)
                return;

            // 3. 공격 대상 방향 바라보기
            CombatFacing.FaceTarget(
                combatant,
                target);

            // 4. 공격 범위 확인 및 이동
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

            // 5. 공격 가능 여부 확인
            if (!CombatAttackTimer.CanAttack(
                combatant.Stats,
                combatant.CombatState))
                return;

            // 6. 공격 실행
            ExecuteAttack(combatant, target);
        }

        private static void ExecuteAttack(
            ICombatant attacker,
            ICombatant target)
        {
            CombatDamageResult result =
                CombatDamageCalculator.Calculate(
                    attacker.Stats,
                    target.Stats,
                    DamageType.Physical);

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