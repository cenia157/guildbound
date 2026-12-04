using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatMovementTest : MonoBehaviour
    {
        private const float AttackRange = 1f;
        private const float Tolerance = 0.001f;

        private readonly List<GameObject> objects = new();

        private TestCombatant mover;
        private TestCombatant target;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Movement Test Started]");

            RunTest("Straight Movement", TestStraightMovement);
            RunTest("Movement Speed Limit", TestMovementSpeedLimit);
            RunTest("Attack Range Entry", TestAttackRangeEntry);
            RunTest("Already In Range", TestAlreadyInRange);
            RunTest("Height Preserved", TestHeightPreserved);
            RunTest("Zero Movement Speed", TestZeroMovementSpeed);
            RunTest("Dead Mover", TestDeadMover);
            RunTest("Dead Target", TestDeadTarget);
            RunTest("Same Team", TestSameTeam);
            RunTest("Zero Delta Time", TestZeroDeltaTime);

            Debug.Log(
                $"[Combat Movement Test Finished]\n" +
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

                Debug.LogError(
                    $"[ERROR] {name}: {exception}");
            }
            finally
            {
                Cleanup();
            }
        }

        private void Setup()
        {
            mover = CreateCombatant(
                "Mover",
                CombatTeam.Adventurer,
                Vector3.zero);

            target = CreateCombatant(
                "Target",
                CombatTeam.Monster,
                new Vector3(5f, 0f, 0f));

            mover.Stats.MovementSpeed = 3f;
        }

        private void Cleanup()
        {
            foreach (GameObject obj in objects)
            {
                Destroy(obj);
            }

            objects.Clear();
        }

        private bool TestStraightMovement()
        {
            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                new Vector3(0.3f, 0f, 0f));
        }

        private bool TestMovementSpeedLimit()
        {
            mover.Stats.MovementSpeed = 2.5f;

            Move(0.2f);

            return Approximately(
                mover.Transform.position.magnitude,
                0.5f);
        }

        private bool TestAttackRangeEntry()
        {
            target.Transform.position =
                new Vector3(1.5f, 0f, 0f);

            Move(1f);

            return Approximately(
                CombatMovement.GetDistance(mover, target),
                AttackRange)
                && CombatMovement.IsInRange(
                    mover,
                    target,
                    AttackRange);
        }

        private bool TestAlreadyInRange()
        {
            target.Transform.position =
                new Vector3(0.9f, 0f, 0f);

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private bool TestHeightPreserved()
        {
            mover.Transform.position =
                new Vector3(0f, 2f, 0f);

            target.Transform.position =
                new Vector3(5f, 5f, 0f);

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                new Vector3(0.3f, 2f, 0f));
        }

        private bool TestZeroMovementSpeed()
        {
            mover.Stats.MovementSpeed = 0f;

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private bool TestDeadMover()
        {
            mover.CombatState.CurrentHealth = 0f;

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private bool TestDeadTarget()
        {
            target.CombatState.CurrentHealth = 0f;

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private bool TestSameTeam()
        {
            target = CreateCombatant(
                "Ally Target",
                CombatTeam.Adventurer,
                new Vector3(5f, 0f, 0f));

            Move(0.1f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private bool TestZeroDeltaTime()
        {
            Move(0f);

            return Approximately(
                mover.Transform.position,
                Vector3.zero);
        }

        private void Move(float deltaTime)
        {
            CombatMovement.MoveTowards(
                mover,
                target,
                AttackRange,
                deltaTime);
        }

        private bool Approximately(float a, float b)
        {
            return Mathf.Abs(a - b) <= Tolerance;
        }

        private bool Approximately(Vector3 a, Vector3 b)
        {
            return Vector3.Distance(a, b) <= Tolerance;
        }

        private TestCombatant CreateCombatant(
            string name,
            CombatTeam team,
            Vector3 position)
        {
            GameObject obj = new GameObject(name);

            obj.transform.position = position;

            objects.Add(obj);

            return new TestCombatant(
                obj.transform,
                name,
                team);
        }

        private class TestCombatant : ICombatant
        {
            public string Id { get; } =
                Guid.NewGuid().ToString();

            public string Name { get; }

            public CombatTeam Team { get; }

            public Transform Transform { get; }

            public CombatStats Stats { get; } = new();

            public CombatState CombatState { get; } =
                new()
                {
                    CurrentHealth = 100f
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