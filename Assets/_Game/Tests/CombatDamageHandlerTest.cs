using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatDamageHandlerTest : MonoBehaviour
    {
        private int totalCount;
        private int passedCount;

        private void Start()
        {
            // 1. 일반 피해
            RunTest(
                "Normal Damage",
                CreateState(100f),
                new CombatDamageResult(20f, false, false),
                80f, 20f, false);

            // 2. 치명타 피해
            RunTest(
                "Critical Damage",
                CreateState(100f),
                new CombatDamageResult(30f, false, true),
                70f, 30f, false);

            // 3. 회피 성공
            RunTest(
                "Evaded Damage",
                CreateState(100f),
                new CombatDamageResult(0f, true, false),
                100f, 0f, false);

            // 4. 완전 방어
            RunTest(
                "Fully Blocked Damage",
                CreateState(100f),
                new CombatDamageResult(0f, false, false),
                100f, 0f, false);

            // 5. 음수 피해
            RunTest(
                "Negative Damage",
                CreateState(100f),
                new CombatDamageResult(-20f, false, false),
                100f, 0f, false);

            // 6. HP와 동일한 피해
            RunTest(
                "Exact Lethal Damage",
                CreateState(100f),
                new CombatDamageResult(100f, false, false),
                0f, 100f, true);

            // 7. HP 초과 피해
            RunTest(
                "Overkill Damage",
                CreateState(100f),
                new CombatDamageResult(150f, false, false),
                0f, 100f, true);

            // 8. 사망 후 추가 피해
            RunTest(
                "Damage To Dead Target",
                CreateState(0f),
                new CombatDamageResult(20f, false, false),
                0f, 0f, true);

            // 9~10. 연속 피해 및 사망
            TestContinuousDamage();

            Debug.Log(
                $"[Combat Damage Handler Test]\n" +
                $"Total: {totalCount}\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {totalCount - passedCount}");

            Debug.Assert(
                totalCount == passedCount,
                "Combat damage handler test failed.");
        }

        private CombatState CreateState(float health)
        {
            return new CombatState
            {
                CurrentHealth = health,
                CurrentMana = 50f
            };
        }

        private void RunTest(
            string testName,
            CombatState targetState,
            CombatDamageResult damageResult,
            float expectedHealth,
            float expectedAppliedDamage,
            bool expectedDead)
        {
            float previousHealth =
                targetState.CurrentHealth;

            float previousMana =
                targetState.CurrentMana;

            float appliedDamage =
                CombatDamageHandler.ApplyDamage(
                    targetState,
                    damageResult);

            ValidateResult(
                testName,
                targetState,
                previousHealth,
                previousMana,
                damageResult.Damage,
                appliedDamage,
                expectedHealth,
                expectedAppliedDamage,
                expectedDead);
        }

        private void TestContinuousDamage()
        {
            CombatState targetState =
                CreateState(100f);

            CombatDamageResult damageResult =
                new CombatDamageResult(
                    30f, false, false);

            float totalAppliedDamage = 0f;

            for (int i = 0; i < 3; i++)
            {
                totalAppliedDamage +=
                    CombatDamageHandler.ApplyDamage(
                        targetState,
                        damageResult);
            }

            // 9. 연속 피해 검증
            ValidateResult(
                "Continuous Damage",
                targetState,
                100f,
                50f,
                90f,
                totalAppliedDamage,
                10f,
                90f,
                false);

            // 10. 연속 피해 후 사망
            RunTest(
                "Death After Continuous Damage",
                targetState,
                new CombatDamageResult(
                    20f, false, false),
                0f, 10f, true);
        }

        private void ValidateResult(
            string testName,
            CombatState targetState,
            float previousHealth,
            float previousMana,
            float requestedDamage,
            float appliedDamage,
            float expectedHealth,
            float expectedAppliedDamage,
            bool expectedDead)
        {
            totalCount++;

            bool healthPassed =
                Mathf.Approximately(
                    targetState.CurrentHealth,
                    expectedHealth);

            bool damagePassed =
                Mathf.Approximately(
                    appliedDamage,
                    expectedAppliedDamage);

            bool deathPassed =
                targetState.IsDead == expectedDead;

            bool manaPassed =
                Mathf.Approximately(
                    targetState.CurrentMana,
                    previousMana);

            bool passed =
                healthPassed &&
                damagePassed &&
                deathPassed &&
                manaPassed;

            if (passed)
                passedCount++;

            Debug.Log(
                $"[Damage Handler Test] {testName}\n" +
                $"Previous HP: {previousHealth:F2}\n" +
                $"Requested Damage: {requestedDamage:F2}\n" +
                $"Applied Damage: {appliedDamage:F2}\n" +
                $"Expected HP: {expectedHealth:F2}\n" +
                $"Actual HP: " +
                $"{targetState.CurrentHealth:F2}\n" +
                $"IsDead: {targetState.IsDead}\n" +
                $"Mana Unchanged: {manaPassed}\n" +
                $"Passed: {passed}");

            Debug.Assert(
                passed,
                $"Damage handler test failed: {testName}");
        }
    }
}