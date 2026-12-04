using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatAttackTimerTest : MonoBehaviour
    {
        private int totalCount;
        private int passedCount;

        private void Start()
        {
            TestAttackInterval();
            TestAttackCooldown();
            TestInvalidAttackSpeed();
            TestDeadCombatant();
            TestInvalidDeltaTime();

            Debug.Log(
                $"[Combat Attack Timer Test]\n" +
                $"Total: {totalCount}\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {totalCount - passedCount}");

            Debug.Assert(
                totalCount == passedCount,
                "Combat attack timer test failed.");
        }

        private void TestAttackInterval()
        {
            // 1. 공격속도 0.5
            CheckFloat(
                "Attack Speed 0.5",
                CombatAttackTimer.GetAttackInterval(0.5f),
                2f);

            // 2. 공격속도 1.0
            CheckFloat(
                "Attack Speed 1.0",
                CombatAttackTimer.GetAttackInterval(1f),
                1f);

            // 3. 공격속도 2.0
            CheckFloat(
                "Attack Speed 2.0",
                CombatAttackTimer.GetAttackInterval(2f),
                0.5f);

            // 4. 공격속도 0
            CheckBool(
                "Zero Attack Speed Interval",
                float.IsPositiveInfinity(
                    CombatAttackTimer.GetAttackInterval(0f)),
                true);
        }

        private void TestAttackCooldown()
        {
            CombatStats stats = new()
            {
                AttackSpeed = 0.5f
            };

            CombatState state = new()
            {
                CurrentHealth = 100f,
                CurrentMana = 50f
            };

            // 5. 최초 공격 가능 여부
            CheckBool(
                "Initial Can Attack",
                CombatAttackTimer.CanAttack(stats, state),
                true);

            // 6. 공격 후 쿨타임 설정
            CombatAttackTimer.ResetCooldown(stats, state);

            CheckFloat(
                "Reset Attack Cooldown",
                state.AttackCooldown,
                2f);

            // 7. 쿨타임 중 공격 불가능
            CheckBool(
                "Cannot Attack During Cooldown",
                CombatAttackTimer.CanAttack(stats, state),
                false);

            // 8. 0.5초 경과
            CombatAttackTimer.Tick(state, 0.5f);

            CheckFloat(
                "Cooldown After 0.5 Seconds",
                state.AttackCooldown,
                1.5f);

            // 9. 쿨타임 중 초기화 방지
            CombatAttackTimer.ResetCooldown(stats, state);

            CheckFloat(
                "Prevent Early Cooldown Reset",
                state.AttackCooldown,
                1.5f);

            // 10. 추가 1.5초 경과
            CombatAttackTimer.Tick(state, 1.5f);

            CheckFloat(
                "Cooldown Completed",
                state.AttackCooldown,
                0f);

            // 11. 쿨타임 종료 후 공격 가능
            CheckBool(
                "Can Attack After Cooldown",
                CombatAttackTimer.CanAttack(stats, state),
                true);

            // 12. 쿨타임보다 긴 시간 경과
            CombatAttackTimer.ResetCooldown(stats, state);
            CombatAttackTimer.Tick(state, 5f);

            CheckFloat(
                "Cooldown Cannot Be Negative",
                state.AttackCooldown,
                0f);
        }

        private void TestInvalidAttackSpeed()
        {
            CombatStats stats = new()
            {
                AttackSpeed = 0f
            };

            CombatState state = new()
            {
                CurrentHealth = 100f
            };

            // 13. 공격속도 0
            CheckBool(
                "Cannot Attack With Zero Speed",
                CombatAttackTimer.CanAttack(stats, state),
                false);

            // 14. 음수 공격속도
            stats.AttackSpeed = -1f;

            CheckBool(
                "Cannot Attack With Negative Speed",
                CombatAttackTimer.CanAttack(stats, state),
                false);
        }

        private void TestDeadCombatant()
        {
            CombatStats stats = new()
            {
                AttackSpeed = 1f
            };

            CombatState state = new()
            {
                CurrentHealth = 0f,
                AttackCooldown = 0f
            };

            // 15. 사망한 캐릭터 공격 불가능
            CheckBool(
                "Dead Combatant Cannot Attack",
                CombatAttackTimer.CanAttack(stats, state),
                false);

            // 16. 사망 후 쿨타임 감소 방지
            state.AttackCooldown = 2f;

            CombatAttackTimer.Tick(state, 1f);

            CheckFloat(
                "Dead Combatant Cooldown Unchanged",
                state.AttackCooldown,
                2f);
        }

        private void TestInvalidDeltaTime()
        {
            CombatState state = new()
            {
                CurrentHealth = 100f,
                AttackCooldown = 2f
            };

            // 17. 음수 deltaTime
            CombatAttackTimer.Tick(state, -1f);

            CheckFloat(
                "Negative DeltaTime Ignored",
                state.AttackCooldown,
                2f);
        }

        private void CheckFloat(
            string testName,
            float actual,
            float expected)
        {
            bool passed =
                Mathf.Approximately(actual, expected);

            PrintResult(
                testName,
                actual.ToString("F4"),
                expected.ToString("F4"),
                passed);
        }

        private void CheckBool(
            string testName,
            bool actual,
            bool expected)
        {
            bool passed = actual == expected;

            PrintResult(
                testName,
                actual.ToString(),
                expected.ToString(),
                passed);
        }

        private void PrintResult(
            string testName,
            string actual,
            string expected,
            bool passed)
        {
            totalCount++;

            if (passed)
                passedCount++;

            Debug.Log(
                $"[Attack Timer Test] {testName}\n" +
                $"Expected: {expected}\n" +
                $"Actual: {actual}\n" +
                $"Passed: {passed}");

            Debug.Assert(
                passed,
                $"Attack timer test failed: {testName}");
        }
    }
}