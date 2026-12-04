using System;
using UnityEngine;
using Guildbound.Core.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatDamageHandler
    {
        public static float ApplyDamage(
            CombatState targetState,
            CombatDamageResult damageResult)
        {
            if (targetState == null)
                throw new ArgumentNullException(
                    nameof(targetState));

            // 이미 사망한 대상
            if (targetState.IsDead)
                return 0f;

            // 회피 성공
            if (damageResult.IsEvaded)
                return 0f;

            // 유효하지 않은 피해량 또는 완전 방어
            if (damageResult.Damage <= 0f)
                return 0f;

            // 피해 적용 전 HP 저장
            float previousHealth =
                targetState.CurrentHealth;

            // 피해 적용 및 최소 HP 제한
            targetState.CurrentHealth = Mathf.Max(
                0f,
                previousHealth - damageResult.Damage);

            // 실제 감소한 HP 반환
            return previousHealth -
                targetState.CurrentHealth;
        }
    }
}