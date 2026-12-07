using UnityEngine;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatMovement
    {
        private const float RangeTolerance = 0.0001f;

        private const float MinAttackDistanceX = 0.2f;
        private const float AttackRangeZ = 0.5f;

        // ========================================
        // XZ 평면 거리 계산
        // ========================================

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

        // ========================================
        // 좌우 공격 범위 판정
        // ========================================

        public static bool IsInRange(
            ICombatant attacker,
            ICombatant target,
            float attackRange)
        {
            if (attacker == null || target == null)
                return false;

            if (attackRange < MinAttackDistanceX)
                return false;

            Vector3 offset =
                attacker.Transform.position -
                target.Transform.position;

            float distanceX = Mathf.Abs(offset.x);
            float distanceZ = Mathf.Abs(offset.z);

            return distanceX >= MinAttackDistanceX - RangeTolerance
                && distanceX <= attackRange + RangeTolerance
                && distanceZ <= AttackRangeZ + RangeTolerance;
        }

        // ========================================
        // 가장 가까운 공격 가능 위치 계산
        // ========================================

        private static Vector3 GetAttackPosition(
            ICombatant attacker,
            ICombatant target,
            float attackRange)
        {
            Vector3 currentPosition =
                attacker.Transform.position;

            Vector3 targetPosition =
                target.Transform.position;

            Vector3 offset =
                currentPosition - targetPosition;

            // 좌측 또는 우측 선택
            float side = offset.x <= 0f ? -1f : 1f;

            // X축 공격 가능 범위로 제한
            float distanceX = Mathf.Clamp(
                Mathf.Abs(offset.x),
                MinAttackDistanceX,
                attackRange);

            // Z축 공격 가능 범위로 제한
            float distanceZ = Mathf.Clamp(
                offset.z,
                -AttackRangeZ,
                AttackRangeZ);

            return new Vector3(
                targetPosition.x + side * distanceX,
                currentPosition.y,
                targetPosition.z + distanceZ);
        }

        // ========================================
        // 공격 가능 위치로 이동
        // ========================================

        public static void MoveTowards(
            ICombatant attacker,
            ICombatant target,
            float attackRange,
            float deltaTime)
        {
            if (attacker == null || target == null)
                return;

            if (!attacker.IsInitialized ||
                !target.IsInitialized)
                return;

            if (attacker.IsDead || target.IsDead)
                return;

            if (attacker.Team == target.Team)
                return;

            if (attackRange < MinAttackDistanceX ||
                deltaTime <= 0f)
                return;

            float movementSpeed =
                attacker.Stats.MovementSpeed;

            if (movementSpeed <= 0f)
                return;

            if (IsInRange(attacker, target, attackRange))
                return;

            Vector3 attackPosition =
                GetAttackPosition(
                    attacker,
                    target,
                    attackRange);

            attacker.Transform.position =
                Vector3.MoveTowards(
                    attacker.Transform.position,
                    attackPosition,
                    movementSpeed * deltaTime);
        }
    }
}