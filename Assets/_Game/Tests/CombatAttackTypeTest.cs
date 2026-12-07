
using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatAttackTypeTest : MonoBehaviour
    {
        private const float Tolerance = 0.001f;

        private readonly List<GameObject> objects = new();

        private TestCombatant attacker;
        private TestCombatant target;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Attack Type Test Started]");

            RunTest("Default Damage Type", TestDefaultDamageType);
            RunTest("Adventurer Physical Attack", TestAdventurerPhysicalAttack);
            RunTest("Adventurer Magical Attack", TestAdventurerMagicalAttack);
            RunTest("Monster Physical Attack", TestMonsterPhysicalAttack);
            RunTest("Monster Magical Attack", TestMonsterMagicalAttack);
            RunTest("Physical Ignores Magic Defense", TestPhysicalIgnoresMagicDefense);
            RunTest("Magical Ignores Physical Defense", TestMagicalIgnoresPhysicalDefense);
            RunTest("Physical Full Defense", TestPhysicalFullDefense);
            RunTest("Magical Full Defense", TestMagicalFullDefense);
            RunTest("Physical Critical", TestPhysicalCritical);
            RunTest("Magical Critical", TestMagicalCritical);
            RunTest("Physical Evasion", TestPhysicalEvasion);
            RunTest("Magical Evasion", TestMagicalEvasion);
            RunTest("Magical Mana Preservation", TestMagicalManaPreservation);
            RunTest("Runtime Damage Type Change", TestRuntimeDamageTypeChange);
            RunTest("Damage Type Independence", TestDamageTypeIndependence);
            RunTest("Magical Attack Cooldown", TestMagicalAttackCooldown);
            RunTest("Magical Attack Death", TestMagicalAttackDeath);

            Debug.Log(
                "[Combat Attack Type Test Finished]\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {failedCount}\n" +
                $"Total: {passedCount + failedCount}");
        }

        // ========================================
        // 테스트 실행 및 초기화
        // ========================================

        private void RunTest(string name, Func<bool> test)
        {
            try
            {
                Setup();

                if (test())
                {
                    passedCount++;
                    Debug.Log($"[PASS] {name}");
                }
                else
                {
                    failedCount++;
                    Debug.LogError($"[FAIL] {name}");
                }
            }
            catch (Exception exception)
            {
                failedCount++;

                Debug.LogError(
                    $"[ERROR] {name}\n{exception}");
            }
            finally
            {
                Cleanup();
            }
        }

        private void Setup()
        {
            attacker = CreateCombatant(
                "Attacker",
                CombatTeam.Adventurer,
                Vector3.zero);

            target = CreateCombatant(
                "Target",
                CombatTeam.Monster,
                new Vector3(1f, 0f, 0f));

            attacker.Stats.PhysicalAttack = 30f;
            attacker.Stats.MagicAttack = 50f;

            target.Stats.PhysicalDefense = 10f;
            target.Stats.MagicDefense = 15f;
        }

        private TestCombatant CreateCombatant(
            string unitName,
            CombatTeam team,
            Vector3 position)
        {
            GameObject obj = new(unitName);

            obj.transform.position = position;

            objects.Add(obj);

            return new TestCombatant(
                unitName,
                team,
                obj.transform);
        }

        private void Cleanup()
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null)
                    Destroy(obj);
            }

            objects.Clear();

            attacker = null;
            target = null;
        }

        private void Tick(float deltaTime = 0.1f)
        {
            CombatUnitProcessor.Tick(
                attacker,
                new ICombatant[]
                {
                    attacker,
                    target
                },
                deltaTime);
        }

        private bool HealthEquals(float expected)
        {
            return Mathf.Abs(
                target.CombatState.CurrentHealth -
                expected) <= Tolerance;
        }

        // ========================================
        // 기본 공격 유형 테스트
        // ========================================

        private bool TestDefaultDamageType()
        {
            CombatStats stats = new();

            return stats.BasicAttackDamageType ==
                DamageType.Physical;
        }

        private bool TestAdventurerPhysicalAttack()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            Tick();

            return HealthEquals(80f);
        }

        private bool TestAdventurerMagicalAttack()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            Tick();

            return HealthEquals(65f);
        }

        private bool TestMonsterPhysicalAttack()
        {
            attacker.Team = CombatTeam.Monster;
            target.Team = CombatTeam.Adventurer;

            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            Tick();

            return HealthEquals(80f);
        }

        private bool TestMonsterMagicalAttack()
        {
            attacker.Team = CombatTeam.Monster;
            target.Team = CombatTeam.Adventurer;

            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            Tick();

            return HealthEquals(65f);
        }

        // ========================================
        // 방어력 분리 테스트
        // ========================================

        private bool TestPhysicalIgnoresMagicDefense()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            target.Stats.MagicDefense = 999f;

            Tick();

            return HealthEquals(80f);
        }

        private bool TestMagicalIgnoresPhysicalDefense()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            target.Stats.PhysicalDefense = 999f;

            Tick();

            return HealthEquals(65f);
        }

        private bool TestPhysicalFullDefense()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            target.Stats.PhysicalDefense = 100f;

            Tick();

            return HealthEquals(100f);
        }

        private bool TestMagicalFullDefense()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            target.Stats.MagicDefense = 100f;

            Tick();

            return HealthEquals(100f);
        }

        // ========================================
        // 치명타 및 회피 테스트
        // ========================================

        private bool TestPhysicalCritical()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            attacker.Stats.CriticalRate = 1f;

            Tick();

            // 30 * 1.5 - 10 = 35
            return HealthEquals(65f);
        }

        private bool TestMagicalCritical()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            attacker.Stats.CriticalRate = 1f;

            Tick();

            // 50 * 1.5 - 15 = 60
            return HealthEquals(40f);
        }

        private bool TestPhysicalEvasion()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            target.Stats.Evasion = 1f;

            Tick();

            return HealthEquals(100f);
        }

        private bool TestMagicalEvasion()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            target.Stats.Evasion = 1f;

            Tick();

            return HealthEquals(100f);
        }

        // ========================================
        // 마나 및 공격 유형 변경 테스트
        // ========================================

        private bool TestMagicalManaPreservation()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            float originalMana =
                attacker.CombatState.CurrentMana;

            Tick();

            return HealthEquals(65f) &&
                Mathf.Approximately(
                    attacker.CombatState.CurrentMana,
                    originalMana);
        }

        private bool TestRuntimeDamageTypeChange()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Physical;

            Tick();

            if (!HealthEquals(80f))
                return false;

            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            Tick(1f);

            // 100 - 20 - 35 = 45
            return HealthEquals(45f);
        }

        private bool TestDamageTypeIndependence()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            return
                attacker.Stats.BasicAttackDamageType ==
                    DamageType.Magical &&
                target.Stats.BasicAttackDamageType ==
                    DamageType.Physical;
        }

        // ========================================
        // 쿨타임 및 사망 테스트
        // ========================================

        private bool TestMagicalAttackCooldown()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            Tick();

            if (!HealthEquals(65f))
                return false;

            if (!Mathf.Approximately(
                attacker.CombatState.AttackCooldown, 1f))
                return false;

            Tick(0.1f);

            if (!HealthEquals(65f))
                return false;

            Tick(1f);

            return HealthEquals(30f);
        }

        private bool TestMagicalAttackDeath()
        {
            attacker.Stats.BasicAttackDamageType =
                DamageType.Magical;

            target.CombatState.CurrentHealth = 10f;

            Tick();

            return HealthEquals(0f) &&
                target.IsDead;
        }

        // ========================================
        // 테스트용 전투 유닛
        // ========================================

        private class TestCombatant : ICombatant
        {
            public string Id { get; } =
                Guid.NewGuid().ToString();

            public string Name { get; }

            public CombatTeam Team { get; set; }

            public Transform Transform { get; }

            public CombatStats Stats { get; }

            public CombatState CombatState { get; }

            public bool IsInitialized { get; set; } = true;

            public bool IsDead => CombatState.IsDead;

            public TestCombatant(
                string unitName,
                CombatTeam team,
                Transform transform)
            {
                Name = unitName;
                Team = team;
                Transform = transform;

                Stats = new CombatStats
                {
                    MaxHealth = 100f,
                    MaxMana = 100f,

                    PhysicalAttack = 30f,
                    MagicAttack = 50f,

                    PhysicalDefense = 0f,
                    MagicDefense = 0f,

                    BasicAttackDamageType =
                        DamageType.Physical,

                    AttackRange = 1f,
                    CriticalRate = 0f,
                    AttackSpeed = 1f,
                    MovementSpeed = 3f,
                    Evasion = 0f
                };

                CombatState = new CombatState
                {
                    CurrentHealth = 100f,
                    CurrentMana = 100f,
                    AttackCooldown = 0f
                };
            }
        }
    }
}
