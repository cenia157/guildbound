using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatAttackRangeTest : MonoBehaviour
    {
        private const float Tolerance = 0.001f;

        private readonly List<GameObject> objects = new();

        private TestCombatant attacker;
        private TestCombatant target;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Attack Range Test Started]");

            RunTest("Default Attack Range", TestDefaultAttackRange);
            RunTest("Melee Attack", TestMeleeAttack);
            RunTest("Medium Range Attack", TestMediumRangeAttack);
            RunTest("Ranged Attack", TestRangedAttack);
            RunTest("Melee Movement", TestMeleeMovement);
            RunTest("Ranged Movement", TestRangedMovement);
            RunTest("Monster Attack Range", TestMonsterAttackRange);
            RunTest("Left Side Attack", TestLeftSideAttack);
            RunTest("Right Side Attack", TestRightSideAttack);
            RunTest("Upper Side Rejected", TestUpperSideRejected);
            RunTest("Lower Side Rejected", TestLowerSideRejected);
            RunTest("Zero Attack Range", TestZeroAttackRange);
            RunTest("Negative Attack Range", TestNegativeAttackRange);
            RunTest("Attack Range Independence", TestAttackRangeIndependence);
            RunTest("Runtime Range Change", TestRuntimeRangeChange);

            Debug.Log(
                "[Combat Attack Range Test Finished]\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {failedCount}\n" +
                $"Total: {passedCount + failedCount}");
        }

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
                Debug.LogError($"[ERROR] {name}: {exception}");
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
                new Vector3(5f, 0f, 0f));
        }

        private TestCombatant CreateCombatant(
            string name,
            CombatTeam team,
            Vector3 position)
        {
            GameObject obj = new(name);

            obj.transform.position = position;
            objects.Add(obj);

            return new TestCombatant(
                obj.transform,
                name,
                team);
        }

        private void Cleanup()
        {
            foreach (GameObject obj in objects)
            {
                Destroy(obj);
            }

            objects.Clear();
        }

        private void Tick(float deltaTime = 0.1f)
        {
            ICombatant[] combatants =
            {
                attacker,
                target
            };

            CombatUnitProcessor.Tick(
                attacker,
                combatants,
                deltaTime);
        }

        private bool HasAttacked()
        {
            return target.CombatState.CurrentHealth <
                   target.Stats.MaxHealth;
        }

        private bool Approximately(float first, float second)
        {
            return Mathf.Abs(first - second) <= Tolerance;
        }

        private bool Approximately(Vector3 first, Vector3 second)
        {
            return Vector3.Distance(first, second) <= Tolerance;
        }

        private bool TestDefaultAttackRange()
        {
            CombatStats stats = new();

            return Approximately(stats.AttackRange, 1f);
        }

        private bool TestMeleeAttack()
        {
            attacker.Stats.AttackRange = 1f;

            target.Transform.position =
                new Vector3(1f, 0f, 0f);

            Tick();

            return HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestMediumRangeAttack()
        {
            attacker.Stats.AttackRange = 2.5f;

            target.Transform.position =
                new Vector3(2.5f, 0f, 0f);

            Tick();

            return HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestRangedAttack()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(4f, 0f, 0f);

            Tick();

            return HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestMeleeMovement()
        {
            attacker.Stats.AttackRange = 1f;

            target.Transform.position =
                new Vector3(4f, 0f, 0f);

            Tick(1f);

            bool movedCorrectly = Approximately(
                attacker.Transform.position,
                new Vector3(3f, 0f, 0f));

            bool notAttacked = !HasAttacked();

            Tick();

            return movedCorrectly &&
                   notAttacked &&
                   HasAttacked();
        }

        private bool TestRangedMovement()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(6f, 0f, 0f);

            Tick(1f);

            bool movedCorrectly = Approximately(
                attacker.Transform.position,
                new Vector3(2f, 0f, 0f));

            bool notAttacked = !HasAttacked();

            Tick();

            return movedCorrectly &&
                   notAttacked &&
                   HasAttacked();
        }

        private bool TestMonsterAttackRange()
        {
            attacker = CreateCombatant(
                "Ranged Monster",
                CombatTeam.Monster,
                Vector3.zero);

            target = CreateCombatant(
                "Adventurer",
                CombatTeam.Adventurer,
                new Vector3(3f, 0f, 0f));

            attacker.Stats.AttackRange = 3f;

            Tick();

            return HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestLeftSideAttack()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(4f, 0f, 0f);

            Tick();

            return HasAttacked();
        }

        private bool TestRightSideAttack()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(-4f, 0f, 0f);

            Tick();

            return HasAttacked();
        }

        private bool TestUpperSideRejected()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(0f, 0f, 2f);

            Tick();

            return !HasAttacked() &&
                   !Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestLowerSideRejected()
        {
            attacker.Stats.AttackRange = 4f;

            target.Transform.position =
                new Vector3(0f, 0f, -2f);

            Tick();

            return !HasAttacked() &&
                   !Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestZeroAttackRange()
        {
            attacker.Stats.AttackRange = 0f;

            Tick(1f);

            return !HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestNegativeAttackRange()
        {
            attacker.Stats.AttackRange = -1f;

            Tick(1f);

            return !HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private bool TestAttackRangeIndependence()
        {
            attacker.Stats.AttackRange = 1f;
            target.Stats.AttackRange = 4f;

            attacker.Stats.AttackRange = 2f;

            return Approximately(
                       attacker.Stats.AttackRange, 2f) &&
                   Approximately(
                       target.Stats.AttackRange, 4f);
        }

        private bool TestRuntimeRangeChange()
        {
            attacker.Stats.AttackRange = 1f;
            attacker.Stats.MovementSpeed = 0f;

            target.Transform.position =
                new Vector3(4f, 0f, 0f);

            Tick();

            bool notAttacked = !HasAttacked();

            attacker.Stats.AttackRange = 4f;

            Tick();

            return notAttacked &&
                   HasAttacked() &&
                   Approximately(
                       attacker.Transform.position,
                       Vector3.zero);
        }

        private class TestCombatant : ICombatant
        {
            public string Id { get; } =
                Guid.NewGuid().ToString();

            public string Name { get; }

            public CombatTeam Team { get; }

            public Transform Transform { get; }

            public CombatStats Stats { get; } = new()
            {
                MaxHealth = 100f,
                MaxMana = 100f,

                PhysicalAttack = 10f,
                MagicAttack = 10f,

                PhysicalDefense = 0f,
                MagicDefense = 0f,

                AttackRange = 1f,
                CriticalRate = 0f,
                AttackSpeed = 1f,
                MovementSpeed = 3f,
                Evasion = 0f
            };

            public CombatState CombatState { get; } = new()
            {
                CurrentHealth = 100f,
                CurrentMana = 100f,
                AttackCooldown = 0f
            };

            public bool IsDead => CombatState.IsDead;

            public bool IsInitialized { get; set; } = true;

            public TestCombatant(
                Transform transform,
                string name,
                CombatTeam team)
            {
                Transform = transform;
                Name = name;
                Team = team;
            }
        }
    }
}