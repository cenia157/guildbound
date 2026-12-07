using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatTargetSelectorTest : MonoBehaviour
    {
        private readonly List<GameObject> objects = new();
        private readonly List<ICombatant> combatants = new();

        private TestCombatant attacker;
        private TestCombatant enemy1;
        private TestCombatant enemy2;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Target Selector Test Started]");

            RunTest("Initial Target Selection",
                TestInitialTargetSelection);

            RunTest("Target Retention",
                TestTargetRetention);

            RunTest("Distant Target Retention",
                TestDistantTargetRetention);

            RunTest("Dead Target Replacement",
                TestDeadTargetReplacement);

            RunTest("Removed Target Replacement",
                TestRemovedTargetReplacement);

            RunTest("Invalid Target ID",
                TestInvalidTargetId);

            RunTest("No Living Enemies",
                TestNoLivingEnemies);

            RunTest("Empty Combatant List",
                TestEmptyCombatantList);

            RunTest("Same Team Target Rejected",
                TestSameTeamTargetRejected);

            RunTest("Self Target Rejected",
                TestSelfTargetRejected);

            RunTest("Uninitialized Target Replacement",
                TestUninitializedTargetReplacement);

            RunTest("Dead Attacker",
                TestDeadAttacker);

            RunTest("Uninitialized Attacker",
                TestUninitializedAttacker);

            RunTest("Null Attacker",
                TestNullAttacker);

            RunTest("Null Combatant List",
                TestNullCombatantList);

            RunTest("Monster Target Retention",
                TestMonsterTargetRetention);

            RunTest("Independent Target State",
                TestIndependentTargetState);

            RunTest("Duplicate Name Target Selection",
                TestDuplicateNameTargetSelection);

            Debug.Log(
                "[Combat Target Selector Test Finished]\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {failedCount}\n" +
                $"Total: {passedCount + failedCount}");
        }

        private void RunTest(
            string testName,
            Func<bool> test)
        {
            try
            {
                Setup();

                if (test())
                {
                    passedCount++;
                    Debug.Log($"[PASS] {testName}");
                }
                else
                {
                    failedCount++;
                    Debug.LogError($"[FAIL] {testName}");
                }
            }
            catch (Exception exception)
            {
                failedCount++;

                Debug.LogError(
                    $"[ERROR] {testName}\n{exception}");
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

            enemy1 = CreateCombatant(
                "Enemy 1",
                CombatTeam.Monster,
                new Vector3(3f, 0f, 0f));

            enemy2 = CreateCombatant(
                "Enemy 2",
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
            combatants.Clear();
        }

        private TestCombatant CreateCombatant(
            string combatantName,
            CombatTeam team,
            Vector3 position)
        {
            GameObject obj =
                new GameObject(combatantName);

            obj.transform.position = position;

            objects.Add(obj);

            TestCombatant combatant =
                new TestCombatant(
                    obj.transform,
                    combatantName,
                    team);

            combatants.Add(combatant);

            return combatant;
        }

        private ICombatant SelectTarget()
        {
            return CombatTargetSelector.SelectTarget(
                attacker,
                combatants);
        }

        // 1. 최초에는 가장 가까운 적 선택
        private bool TestInitialTargetSelection()
        {
            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 2. 다른 적이 가까워져도 기존 대상 유지
        private bool TestTargetRetention()
        {
            SelectTarget();

            enemy2.Transform.position =
                new Vector3(1f, 0f, 0f);

            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 3. 기존 대상이 멀어져도 유지
        private bool TestDistantTargetRetention()
        {
            SelectTarget();

            enemy1.Transform.position =
                new Vector3(100f, 0f, 0f);

            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 4. 기존 대상 사망 시 새로운 대상 선택
        private bool TestDeadTargetReplacement()
        {
            SelectTarget();

            enemy1.CombatState.CurrentHealth = 0f;

            ICombatant target = SelectTarget();

            return target == enemy2
                && attacker.CombatState.CurrentTargetId
                    == enemy2.Id;
        }

        // 5. 기존 대상이 목록에서 제거된 경우
        private bool TestRemovedTargetReplacement()
        {
            SelectTarget();

            combatants.Remove(enemy1);

            ICombatant target = SelectTarget();

            return target == enemy2
                && attacker.CombatState.CurrentTargetId
                    == enemy2.Id;
        }

        // 6. 존재하지 않는 ID가 저장된 경우
        private bool TestInvalidTargetId()
        {
            attacker.CombatState.CurrentTargetId =
                "InvalidTargetId";

            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 7. 모든 적이 사망한 경우
        private bool TestNoLivingEnemies()
        {
            SelectTarget();

            enemy1.CombatState.CurrentHealth = 0f;
            enemy2.CombatState.CurrentHealth = 0f;

            ICombatant target = SelectTarget();

            return target == null
                && string.IsNullOrEmpty(
                    attacker.CombatState.CurrentTargetId);
        }

        // 8. 전투 객체 목록이 비어 있는 경우
        private bool TestEmptyCombatantList()
        {
            SelectTarget();

            combatants.Clear();

            ICombatant target = SelectTarget();

            return target == null
                && string.IsNullOrEmpty(
                    attacker.CombatState.CurrentTargetId);
        }

        // 9. 같은 팀을 대상으로 지정한 경우
        private bool TestSameTeamTargetRejected()
        {
            TestCombatant ally = CreateCombatant(
                "Ally",
                CombatTeam.Adventurer,
                new Vector3(1f, 0f, 0f));

            attacker.CombatState.CurrentTargetId =
                ally.Id;

            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 10. 자기 자신을 대상으로 지정한 경우
        private bool TestSelfTargetRejected()
        {
            attacker.CombatState.CurrentTargetId =
                attacker.Id;

            ICombatant target = SelectTarget();

            return target == enemy1
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id;
        }

        // 11. 기존 대상이 초기화되지 않은 상태인 경우
        private bool TestUninitializedTargetReplacement()
        {
            SelectTarget();

            enemy1.IsInitialized = false;

            ICombatant target = SelectTarget();

            return target == enemy2
                && attacker.CombatState.CurrentTargetId
                    == enemy2.Id;
        }

        // 12. 공격자가 사망한 경우
        private bool TestDeadAttacker()
        {
            attacker.CombatState.CurrentHealth = 0f;

            ICombatant target = SelectTarget();

            return target == null;
        }

        // 13. 공격자가 초기화되지 않은 경우
        private bool TestUninitializedAttacker()
        {
            attacker.IsInitialized = false;

            ICombatant target = SelectTarget();

            return target == null;
        }

        // 14. 공격자가 null인 경우
        private bool TestNullAttacker()
        {
            ICombatant target =
                CombatTargetSelector.SelectTarget(
                    null,
                    combatants);

            return target == null;
        }

        // 15. 전투 객체 목록이 null인 경우
        private bool TestNullCombatantList()
        {
            ICombatant target =
                CombatTargetSelector.SelectTarget(
                    attacker,
                    null);

            return target == null;
        }

        // 16. 몬스터도 동일하게 대상 유지
        private bool TestMonsterTargetRetention()
        {
            TestCombatant ally = CreateCombatant(
                "Second Adventurer",
                CombatTeam.Adventurer,
                new Vector3(-5f, 0f, 0f));

            ICombatant firstTarget =
                CombatTargetSelector.SelectTarget(
                    enemy1,
                    combatants);

            ally.Transform.position =
                new Vector3(2.5f, 0f, 0f);

            ICombatant secondTarget =
                CombatTargetSelector.SelectTarget(
                    enemy1,
                    combatants);

            return firstTarget == attacker
                && secondTarget == attacker
                && enemy1.CombatState.CurrentTargetId
                    == attacker.Id;
        }

        // 17. 각 객체의 공격 대상 상태가 독립적인지 확인
        private bool TestIndependentTargetState()
        {
            TestCombatant ally = CreateCombatant(
                "Second Adventurer",
                CombatTeam.Adventurer,
                new Vector3(6f, 0f, 0f));

            ICombatant firstTarget = SelectTarget();

            ICombatant secondTarget =
                CombatTargetSelector.SelectTarget(
                    ally,
                    combatants);

            return firstTarget == enemy1
                && secondTarget == enemy2
                && attacker.CombatState.CurrentTargetId
                    == enemy1.Id
                && ally.CombatState.CurrentTargetId
                    == enemy2.Id;
        }

        // 18. 이름이 같아도 ID로 구분하는지 확인
        private bool TestDuplicateNameTargetSelection()
        {
            TestCombatant slime1 = CreateCombatant(
                "Slime",
                CombatTeam.Monster,
                new Vector3(1f, 0f, 0f));

            TestCombatant slime2 = CreateCombatant(
                "Slime",
                CombatTeam.Monster,
                new Vector3(2f, 0f, 0f));

            ICombatant firstTarget = SelectTarget();

            slime2.Transform.position =
                new Vector3(0.5f, 0f, 0f);

            ICombatant retainedTarget = SelectTarget();

            slime1.CombatState.CurrentHealth = 0f;

            ICombatant replacementTarget = SelectTarget();

            return slime1.Name == slime2.Name
                && slime1.Id != slime2.Id
                && firstTarget == slime1
                && retainedTarget == slime1
                && replacementTarget == slime2
                && attacker.CombatState.CurrentTargetId
                    == slime2.Id;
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
                string combatantName,
                CombatTeam team)
            {
                Transform = transform;
                Name = combatantName;
                Team = team;
            }
        }
    }
}