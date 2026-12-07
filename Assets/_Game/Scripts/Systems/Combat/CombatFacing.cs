using UnityEngine;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatFacing
    {
        private const float DirectionTolerance = 0.0001f;

        // ========================================
        // 공격 대상 방향 바라보기
        // ========================================

        public static void FaceTarget(
            ICombatant combatant,
            ICombatant target)
        {
            if (combatant == null || target == null)
                return;

            if (!combatant.IsInitialized ||
                !target.IsInitialized)
                return;

            if (combatant.IsDead || target.IsDead)
                return;

            if (combatant.Team == target.Team)
                return;

            float offsetX =
                target.Transform.position.x -
                combatant.Transform.position.x;

            // 오른쪽 바라보기
            if (offsetX > DirectionTolerance)
            {
                combatant.Transform.rotation =
                    Quaternion.identity;
            }

            // 왼쪽 바라보기
            else if (offsetX < -DirectionTolerance)
            {
                combatant.Transform.rotation =
                    Quaternion.Euler(0f, 180f, 0f);
            }
        }
    }
}