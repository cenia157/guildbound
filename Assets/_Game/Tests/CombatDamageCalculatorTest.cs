using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatDamageCalculatorTest : MonoBehaviour
    {
        private int totalCount;
        private int passedCount;

        private void Start()
        {
            // 공격자 스탯
            CombatStats attacker = new()
            {
                PhysicalAttack = 20f,
                MagicAttack = 30f,
                CriticalRate = 0f
            };

            // 방어자 스탯
            CombatStats defender = new()
            {
                PhysicalDefense = 5f,
                MagicDefense = 10f,
                Evasion = 0f
            };

            // 1. 일반 물리 공격
            RunTest(
                "Normal Physical Attack",
                attacker, defender,
                DamageType.Physical,
                15f, false, false);

            // 2. 일반 마법 공격
            RunTest(
                "Normal Magical Attack",
                attacker, defender,
                DamageType.Magical,
                20f, false, false);

            // 3. 물리 치명타
            attacker.CriticalRate = 1f;

            RunTest(
                "Physical Critical Attack",
                attacker, defender,
                DamageType.Physical,
                25f, false, true);

            // 4. 마법 치명타
            RunTest(
                "Magical Critical Attack",
                attacker, defender,
                DamageType.Magical,
                35f, false, true);

            // 5. 공격력과 방어력이 동일
            attacker.CriticalRate = 0f;
            defender.PhysicalDefense = 20f;

            RunTest(
                "Equal Attack and Defense",
                attacker, defender,
                DamageType.Physical,
                0f, false, false);

            // 6. 방어력이 공격력보다 높음
            defender.PhysicalDefense = 30f;

            RunTest(
                "Defense Greater Than Attack",
                attacker, defender,
                DamageType.Physical,
                0f, false, false);

            // 7. 치명타로 방어력 극복
            attacker.CriticalRate = 1f;
            defender.PhysicalDefense = 25f;

            RunTest(
                "Critical Overcomes Defense",
                attacker, defender,
                DamageType.Physical,
                5f, false, true);

            // 8. 일반 공격 회피
            attacker.CriticalRate = 0f;
            defender.PhysicalDefense = 5f;
            defender.Evasion = 1f;

            RunTest(
                "Normal Attack Evaded",
                attacker, defender,
                DamageType.Physical,
                0f, true, false);

            // 9. 회피가 치명타보다 우선
            attacker.CriticalRate = 1f;

            RunTest(
                "Evasion Before Critical",
                attacker, defender,
                DamageType.Physical,
                0f, true, false);

            // 10. 치명타 피해 완전 방어
            defender.Evasion = 0f;
            defender.PhysicalDefense = 40f;

            RunTest(
                "Critical Attack Fully Blocked",
                attacker, defender,
                DamageType.Physical,
                0f, false, true);

            // 최종 테스트 결과
            Debug.Log(
                $"[Combat Damage Calculator Test]\n" +
                $"Total: {totalCount}\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {totalCount - passedCount}");

            Debug.Assert(
                totalCount == passedCount,
                "Combat damage calculator test failed.");
        }

        private void RunTest(
            string testName,
            CombatStats attacker,
            CombatStats defender,
            DamageType damageType,
            float expectedDamage,
            bool expectedEvaded,
            bool expectedCritical)
        {
            totalCount++;

            CombatDamageResult result =
                CombatDamageCalculator.Calculate(
                    attacker,
                    defender,
                    damageType);

            bool damagePassed = Mathf.Approximately(
                result.Damage,
                expectedDamage);

            bool evasionPassed =
                result.IsEvaded == expectedEvaded;

            bool criticalPassed =
                result.IsCritical == expectedCritical;

            bool passed =
                damagePassed &&
                evasionPassed &&
                criticalPassed;

            if (passed)
                passedCount++;

            Debug.Log(
                $"[Damage Test] {testName}\n" +
                $"Damage Type: {damageType}\n" +
                $"Expected Damage: {expectedDamage:F2}\n" +
                $"Actual Damage: {result.Damage:F2}\n" +
                $"IsEvaded: {result.IsEvaded}\n" +
                $"IsCritical: {result.IsCritical}\n" +
                $"Passed: {passed}");

            Debug.Assert(
                passed,
                $"Damage test failed: {testName}");
        }
    }
}