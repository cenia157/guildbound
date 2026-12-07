using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatFacingTest : MonoBehaviour
    {
        private const float Tolerance = 0.01f;

        private readonly List<GameObject> objects = new();

        private TestCombatant combatant;
        private TestCombatant target;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Facing Test Started]");

            // 기본 방향 전환
            RunTest("Face Right", TestFaceRight);
            RunTest("Face Left", TestFaceLeft);
            RunTest("Left To Right", TestLeftToRight);
            RunTest("Right To Left", TestRightToLeft);

            // 좌표 및 허용 오차
            RunTest("Same X Position", TestSameXPosition);
            RunTest("Ignore Z Position", TestIgnoreZPosition);
            RunTest("Ignore Y Position", TestIgnoreYPosition);
            RunTest("Direction Tolerance", TestDirectionTolerance);

            // 예외 상황
            RunTest("Dead Combatant", TestDeadCombatant);
            RunTest("Dead Target", TestDeadTarget);
            RunTest("Same Team", TestSameTeam);

            RunTest(
                "Uninitialized Combatant",
                TestUninitializedCombatant);

            RunTest(
                "Uninitialized Target",
                TestUninitializedTarget);

            RunTest("Null Combatant", TestNullCombatant);
            RunTest("Null Target", TestNullTarget);

            // 공통 규칙
            RunTest("Monster Facing", TestMonsterFacing);
            RunTest("Position Preserved", TestPositionPreserved);

            Debug.Log(
                "[Combat Facing Test Finished]\n" +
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
            combatant = CreateCombatant(
                "Adventurer",
                CombatTeam.Adventurer,
                Vector3.zero);

            target = CreateCombatant(
                "Monster",
                CombatTeam.Monster,
                new Vector3(5f, 0f, 0f));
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
        // 기본 방향 전환 테스트
        // ========================================

        private bool TestFaceRight()
        {
            target.Transform.position =
                new Vector3(5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestFaceLeft()
        {
            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingLeft();
        }

        private bool TestLeftToRight()
        {
            combatant.Transform.rotation =
                Quaternion.Euler(0f, 180f, 0f);

            target.Transform.position =
                new Vector3(5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestRightToLeft()
        {
            combatant.Transform.rotation =
                Quaternion.identity;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingLeft();
        }

        // ========================================
        // 좌표 및 허용 오차 테스트
        // ========================================

        private bool TestSameXPosition()
        {
            combatant.Transform.rotation =
                Quaternion.Euler(0f, 180f, 0f);

            target.Transform.position =
                new Vector3(0f, 0f, 5f);

            FaceTarget();

            return IsFacingLeft();
        }

        private bool TestIgnoreZPosition()
        {
            target.Transform.position =
                new Vector3(5f, 0f, -10f);

            FaceTarget();

            bool rightPassed = IsFacingRight();

            target.Transform.position =
                new Vector3(-5f, 0f, 10f);

            FaceTarget();

            return rightPassed && IsFacingLeft();
        }

        private bool TestIgnoreYPosition()
        {
            target.Transform.position =
                new Vector3(-5f, 10f, 0f);

            FaceTarget();

            return IsFacingLeft();
        }

        private bool TestDirectionTolerance()
        {
            combatant.Transform.rotation =
                Quaternion.Euler(0f, 180f, 0f);

            target.Transform.position =
                new Vector3(0.00001f, 0f, 0f);

            FaceTarget();

            return IsFacingLeft();
        }

        // ========================================
        // 예외 상황 테스트
        // ========================================

        private bool TestDeadCombatant()
        {
            combatant.CombatState.CurrentHealth = 0f;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestDeadTarget()
        {
            target.CombatState.CurrentHealth = 0f;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestSameTeam()
        {
            target = CreateCombatant(
                "Ally",
                CombatTeam.Adventurer,
                new Vector3(-5f, 0f, 0f));

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestUninitializedCombatant()
        {
            combatant.IsInitialized = false;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestUninitializedTarget()
        {
            target.IsInitialized = false;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingRight();
        }

        private bool TestNullCombatant()
        {
            CombatFacing.FaceTarget(null, target);

            return true;
        }

        private bool TestNullTarget()
        {
            CombatFacing.FaceTarget(combatant, null);

            return IsFacingRight();
        }

        // ========================================
        // 공통 규칙 테스트
        // ========================================

        private bool TestMonsterFacing()
        {
            combatant = CreateCombatant(
                "Monster Attacker",
                CombatTeam.Monster,
                Vector3.zero);

            target = CreateCombatant(
                "Adventurer Target",
                CombatTeam.Adventurer,
                new Vector3(-5f, 0f, 0f));

            FaceTarget();

            bool leftPassed = IsFacingLeft();

            target.Transform.position =
                new Vector3(5f, 0f, 0f);

            FaceTarget();

            return leftPassed && IsFacingRight();
        }

        private bool TestPositionPreserved()
        {
            Vector3 originalPosition =
                new Vector3(2f, 3f, 4f);

            combatant.Transform.position =
                originalPosition;

            target.Transform.position =
                new Vector3(-5f, 0f, 0f);

            FaceTarget();

            return IsFacingLeft()
                && Vector3.Distance(
                    combatant.Transform.position,
                    originalPosition) <= Tolerance;
        }

        // ========================================
        // 공통 메서드
        // ========================================

        private void FaceTarget()
        {
            CombatFacing.FaceTarget(
                combatant,
                target);
        }

        private bool IsFacingRight()
        {
            return Quaternion.Angle(
                combatant.Transform.rotation,
                Quaternion.identity) <= Tolerance;
        }

        private bool IsFacingLeft()
        {
            return Quaternion.Angle(
                combatant.Transform.rotation,
                Quaternion.Euler(0f, 180f, 0f))
                <= Tolerance;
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