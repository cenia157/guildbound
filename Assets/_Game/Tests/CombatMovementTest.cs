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

            // 기존 이동 테스트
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

            // 좌우 공격 범위 테스트
            RunTest("Left Side Attack", TestLeftSideAttack);
            RunTest("Right Side Attack", TestRightSideAttack);
            RunTest("Upper Side Rejected", TestUpperSideRejected);
            RunTest("Lower Side Rejected", TestLowerSideRejected);
            RunTest("Center Rejected", TestCenterRejected);
            RunTest("Rectangle Corner", TestRectangleCorner);

            // 좌우 공격 위치 이동 테스트
            RunTest("Move From Upper Side", TestMoveFromUpperSide);
            RunTest("Move From Lower Side", TestMoveFromLowerSide);
            RunTest("Move From Center", TestMoveFromCenter);

            // 공통 규칙 테스트
            RunTest("Monster Side Attack", TestMonsterSideAttack);
            RunTest("Overlap Allowed", TestOverlapAllowed);

            Debug.Log(
                "[Combat Movement Test Finished]\n" +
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
                Debug.LogError($"[ERROR] {name}\n{exception}");
            }
            finally
            {
                Cleanup();
            }
        }

        private void Setup()
        {
            mover = CreateCombatant(
                "Adventurer",
                CombatTeam.Adventurer,
                Vector3.zero);

            target = CreateCombatant(
                "Monster",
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

        // ========================================
        // 기존 이동 테스트
        // ========================================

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
                && IsInRange();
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
                "Ally",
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

        // ========================================
        // 좌우 공격 범위 테스트
        // ========================================

        private bool TestLeftSideAttack()
        {
            SetPositions(
                new Vector3(-0.8f, 0f, 0f));

            return IsInRange();
        }

        private bool TestRightSideAttack()
        {
            SetPositions(
                new Vector3(0.8f, 0f, 0f));

            return IsInRange();
        }

        private bool TestUpperSideRejected()
        {
            SetPositions(
                new Vector3(0f, 0f, 0.8f));

            return !IsInRange();
        }

        private bool TestLowerSideRejected()
        {
            SetPositions(
                new Vector3(0f, 0f, -0.8f));

            return !IsInRange();
        }

        private bool TestCenterRejected()
        {
            SetPositions(Vector3.zero);

            return !IsInRange();
        }

        private bool TestRectangleCorner()
        {
            SetPositions(
                new Vector3(1f, 0f, 0.5f));

            return IsInRange();
        }

        // ========================================
        // 좌우 공격 위치 이동 테스트
        // ========================================

        private bool TestMoveFromUpperSide()
        {
            SetPositions(
                new Vector3(0f, 0f, 2f));

            Move(1f);

            return IsInRange()
                && Approximately(
                    mover.Transform.position,
                    new Vector3(-0.2f, 0f, 0.5f));
        }

        private bool TestMoveFromLowerSide()
        {
            SetPositions(
                new Vector3(0f, 0f, -2f));

            Move(1f);

            return IsInRange()
                && Approximately(
                    mover.Transform.position,
                    new Vector3(-0.2f, 0f, -0.5f));
        }

        private bool TestMoveFromCenter()
        {
            SetPositions(Vector3.zero);

            Move(1f);

            return IsInRange()
                && Approximately(
                    mover.Transform.position,
                    new Vector3(-0.2f, 0f, 0f));
        }

        // ========================================
        // 공통 규칙 테스트
        // ========================================

        private bool TestMonsterSideAttack()
        {
            mover = CreateCombatant(
                "Monster Attacker",
                CombatTeam.Monster,
                new Vector3(0f, 0f, 0.8f));

            target = CreateCombatant(
                "Adventurer Target",
                CombatTeam.Adventurer,
                Vector3.zero);

            mover.Stats.MovementSpeed = 3f;

            bool upperRejected = !IsInRange();

            Move(1f);

            bool sideAccepted = IsInRange();

            return upperRejected && sideAccepted;
        }

        private bool TestOverlapAllowed()
        {
            TestCombatant ally = CreateCombatant(
                "Ally",
                CombatTeam.Adventurer,
                new Vector3(4f, 0f, 0f));

            Move(2f);

            return IsInRange()
                && Approximately(
                    mover.Transform.position,
                    ally.Transform.position);
        }

        // ========================================
        // 공통 메서드
        // ========================================

        private void SetPositions(Vector3 moverPosition)
        {
            mover.Transform.position = moverPosition;
            target.Transform.position = Vector3.zero;
        }

        private void Move(float deltaTime)
        {
            CombatMovement.MoveTowards(
                mover,
                target,
                AttackRange,
                deltaTime);
        }

        private bool IsInRange()
        {
            return CombatMovement.IsInRange(
                mover,
                target,
                AttackRange);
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

        // ========================================
        // 테스트용 전투 객체
        // ========================================

        private class TestCombatant : ICombatant
        {
            public string Id { get; } =
                Guid.NewGuid().ToString();

            public string Name { get; }

            public CombatTeam Team { get; }

            public Transform Transform { get; }

            public CombatStats Stats { get; } = new();

            public CombatState CombatState { get; } = new()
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