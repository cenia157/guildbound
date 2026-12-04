using System;
using UnityEngine;
using Guildbound.Core.Combat;
using Random = UnityEngine.Random;

namespace Guildbound.Systems.Combat
{
    public static class CombatDamageCalculator
    {
        private const float CriticalMultiplier = 1.5f;

        public static CombatDamageResult Calculate(
            CombatStats attackerStats,
            CombatStats defenderStats,
            DamageType damageType)
        {
            if (attackerStats == null)
                throw new ArgumentNullException(
                    nameof(attackerStats));

            if (defenderStats == null)
                throw new ArgumentNullException(
                    nameof(defenderStats));

            // 1. 공격력과 방어력 선택
            float attack = damageType switch
            {
                DamageType.Physical =>
                    attackerStats.PhysicalAttack,

                DamageType.Magical =>
                    attackerStats.MagicAttack,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(damageType))
            };

            float defense = damageType switch
            {
                DamageType.Physical =>
                    defenderStats.PhysicalDefense,

                DamageType.Magical =>
                    defenderStats.MagicDefense,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(damageType))
            };

            // 2. 회피 판정
            if (RollProbability(defenderStats.Evasion))
            {
                return new CombatDamageResult(
                    0f,
                    true,
                    false);
            }

            // 3. 치명타 판정
            bool isCritical = RollProbability(
                attackerStats.CriticalRate);

            // 4. 치명타 배율 적용
            if (isCritical)
                attack *= CriticalMultiplier;

            // 5. 방어력 차감 및 최소 피해량 제한
            float damage = Mathf.Max(
                0f,
                attack - defense);

            // 6. 계산 결과 반환
            return new CombatDamageResult(
                damage,
                false,
                isCritical);
        }

        private static bool RollProbability(
            float probability)
        {
            probability = Mathf.Clamp01(probability);

            if (probability <= 0f)
                return false;

            if (probability >= 1f)
                return true;

            return Random.value < probability;
        }
    }
}