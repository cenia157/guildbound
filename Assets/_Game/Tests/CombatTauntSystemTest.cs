using System;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatTauntSystemTest : MonoBehaviour
    {
        private readonly List<GameObject> objects = new();
        private readonly List<ICombatant> combatants = new();

        private TestCombatant monster;
        private TestCombatant archer;
        private TestCombatant tank;
        private TestCombatant secondTank;

        private int passedCount;
        private int failedCount;

        private void Start()
        {
            Debug.Log("[Combat Taunt System Test Started]");

            RunTest("Apply Taunt", TestApplyTaunt);
            RunTest("Taunt Target Priority", TestTauntPriority);
            RunTest("Original Target Preservation", TestOriginalTarget);
            RunTest("Taunt Timer", TestTauntTimer);
            RunTest("Taunt Expiration", TestTauntExpiration);
            RunTest("Original Target Restoration", TestTargetRestoration);
            RunTest("Dead Original Target", TestDeadOriginalTarget);
            RunTest("Dead Taunt Caster", TestDeadCaster);
            RunTest("Removed Taunt Caster", TestRemovedCaster);
            RunTest("Uninitialized Taunt Caster", TestUninitializedCaster);
            RunTest("Dead Taunted Unit", TestDeadTauntedUnit);
            RunTest("Multiple Taunts", TestMultipleTaunts);
            RunTest("Taunt Refresh", TestTauntRefresh);
            RunTest("Same Team Rejected", TestSameTeam);
            RunTest("Self Taunt Rejected", TestSelfTaunt);
            RunTest("Dead Caster Rejected", TestDeadCasterRejected);
            RunTest("Dead Target Rejected", TestDeadTargetRejected);
            RunTest("Invalid Duration Rejected", TestInvalidDuration);
            RunTest("Null Arguments Rejected", TestNullArguments);
            RunTest("Uninitialized Unit Rejected", TestUninitializedUnit);
            RunTest("Independent Taunt State", TestIndependentState);
            RunTest("Monster Taunt", TestMonsterTaunt);
            RunTest("Distant Taunt Caster", TestDistantCaster);
            RunTest("Manual Taunt Clear", TestClearTaunt);
            RunTest("Processor Integration", TestProcessorIntegration);

            Debug.Log(
                "[Combat Taunt System Test Finished]\n" +
                $"Passed: {passedCount}\n" +
                $"Failed: {failedCount}\n" +
                $"Total: {passedCount + failedCount}");
        }

        private void RunTest(string testName, Func<bool> test)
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
            monster = CreateCombatant(
                "Slime",
                CombatTeam.Monster,
                Vector3.zero);

            archer = CreateCombatant(
                "Archer",
                CombatTeam.Adventurer,
                new Vector3(1f, 0f, 0f));

            tank = CreateCombatant(
                "Tank",
                CombatTeam.Adventurer,
                new Vector3(3f, 0f, 0f));

            secondTank = CreateCombatant(
                "Second Tank",
                CombatTeam.Adventurer,
                new Vector3(5f, 0f, 0f));

            CombatTargetSelector.SelectTarget(
                monster,
                combatants);
        }

        private TestCombatant CreateCombatant(
            string unitName,
            CombatTeam team,
            Vector3 position)
        {
            GameObject obj = new GameObject(unitName);

            obj.transform.position = position;

            objects.Add(obj);

            TestCombatant combatant = new TestCombatant(
                unitName,
                team,
                obj.transform);

            combatants.Add(combatant);

            return combatant;
        }

        private void Cleanup()
        {
            foreach (GameObject obj in objects)
            {
                if (obj != null)
                    Destroy(obj);
            }

            objects.Clear();
            combatants.Clear();
        }

        private ICombatant SelectTarget()
        {
            return CombatTargetSelector.SelectTarget(
                monster,
                combatants);
        }

        private bool ApplyTaunt(float duration = 5f)
        {
            return CombatTauntSystem.ApplyTaunt(
                tank,
                monster,
                duration);
        }

        private bool IsTauntCleared()
        {
            return !CombatTauntSystem.IsTaunted(
                       monster.CombatState)
                && string.IsNullOrEmpty(
                       monster.CombatState.TauntTargetId)
                && Mathf.Approximately(
                       monster.CombatState.TauntRemainingTime,
                       0f);
        }

        // 1. 도발 적용
        private bool TestApplyTaunt()
        {
            bool applied = ApplyTaunt();

            return applied
                && CombatTauntSystem.IsTaunted(
                    monster.CombatState)
                && monster.CombatState.TauntTargetId == tank.Id
                && Mathf.Approximately(
                    monster.CombatState.TauntRemainingTime,
                    5f);
        }

        // 2. 도발 대상 우선 선택
        private bool TestTauntPriority()
        {
            ApplyTaunt();

            return SelectTarget() == tank;
        }

        // 3. 기존 공격 대상 보존
        private bool TestOriginalTarget()
        {
            ApplyTaunt();

            ICombatant selected = SelectTarget();

            return selected == tank
                && monster.CombatState.CurrentTargetId
                    == archer.Id;
        }

        // 4. 도발 지속 시간 감소
        private bool TestTauntTimer()
        {
            ApplyTaunt();

            CombatTauntSystem.Tick(monster, 2f);

            return Mathf.Approximately(
                       monster.CombatState.TauntRemainingTime,
                       3f)
                && SelectTarget() == tank;
        }

        // 5. 도발 지속 시간 만료
        private bool TestTauntExpiration()
        {
            ApplyTaunt();

            CombatTauntSystem.Tick(monster, 5f);

            return IsTauntCleared();
        }

        // 6. 기존 공격 대상으로 복귀
        private bool TestTargetRestoration()
        {
            ApplyTaunt();

            bool forcedTarget = SelectTarget() == tank;

            CombatTauntSystem.Tick(monster, 5f);

            return forcedTarget
                && SelectTarget() == archer
                && monster.CombatState.CurrentTargetId
                    == archer.Id;
        }

        // 7. 도발 종료 시 기존 대상이 사망한 경우
        private bool TestDeadOriginalTarget()
        {
            ApplyTaunt();

            archer.CombatState.CurrentHealth = 0f;

            CombatTauntSystem.Tick(monster, 5f);

            return SelectTarget() == tank
                && monster.CombatState.CurrentTargetId
                    == tank.Id;
        }

        // 8. 도발 시전자 사망
        private bool TestDeadCaster()
        {
            ApplyTaunt();

            tank.CombatState.CurrentHealth = 0f;

            return SelectTarget() == archer
                && IsTauntCleared();
        }

        // 9. 도발 시전자가 전투 목록에서 제거됨
        private bool TestRemovedCaster()
        {
            ApplyTaunt();

            combatants.Remove(tank);

            return SelectTarget() == archer
                && IsTauntCleared();
        }

        // 10. 도발 시전자가 초기화되지 않은 상태
        private bool TestUninitializedCaster()
        {
            ApplyTaunt();

            tank.IsInitialized = false;

            return SelectTarget() == archer
                && IsTauntCleared();
        }

        // 11. 도발에 걸린 개체 사망
        private bool TestDeadTauntedUnit()
        {
            ApplyTaunt();

            monster.CombatState.CurrentHealth = 0f;

            CombatTauntSystem.Tick(monster, 0.1f);

            return IsTauntCleared()
                && SelectTarget() == null;
        }

        // 12. 중복 도발
        private bool TestMultipleTaunts()
        {
            ApplyTaunt();

            bool applied = CombatTauntSystem.ApplyTaunt(
                secondTank,
                monster,
                3f);

            return applied
                && SelectTarget() == secondTank
                && monster.CombatState.CurrentTargetId
                    == archer.Id
                && Mathf.Approximately(
                    monster.CombatState.TauntRemainingTime,
                    3f);
        }

        // 13. 동일 시전자의 도발 재적용
        private bool TestTauntRefresh()
        {
            ApplyTaunt();

            CombatTauntSystem.Tick(monster, 3f);

            ApplyTaunt();

            return SelectTarget() == tank
                && Mathf.Approximately(
                    monster.CombatState.TauntRemainingTime,
                    5f);
        }

        // 14. 아군 도발 방지
        private bool TestSameTeam()
        {
            return !CombatTauntSystem.ApplyTaunt(
                       tank,
                       archer,
                       5f)
                && !CombatTauntSystem.IsTaunted(
                       archer.CombatState);
        }

        // 15. 자기 자신 도발 방지
        private bool TestSelfTaunt()
        {
            return !CombatTauntSystem.ApplyTaunt(
                       tank,
                       tank,
                       5f)
                && !CombatTauntSystem.IsTaunted(
                       tank.CombatState);
        }

        // 16. 사망한 시전자의 도발 방지
        private bool TestDeadCasterRejected()
        {
            tank.CombatState.CurrentHealth = 0f;

            return !ApplyTaunt()
                && IsTauntCleared();
        }

        // 17. 사망한 대상에게 도발 적용 방지
        private bool TestDeadTargetRejected()
        {
            monster.CombatState.CurrentHealth = 0f;

            return !ApplyTaunt()
                && IsTauntCleared();
        }

        // 18. 잘못된 지속 시간 방지
        private bool TestInvalidDuration()
        {
            return !ApplyTaunt(0f)
                && !ApplyTaunt(-1f)
                && !ApplyTaunt(float.NaN)
                && !ApplyTaunt(float.PositiveInfinity)
                && IsTauntCleared();
        }

        // 19. null 인수 방지
        private bool TestNullArguments()
        {
            return !CombatTauntSystem.ApplyTaunt(
                       null, monster, 5f)
                && !CombatTauntSystem.ApplyTaunt(
                       tank, null, 5f)
                && IsTauntCleared();
        }

        // 20. 초기화되지 않은 개체 방지
        private bool TestUninitializedUnit()
        {
            tank.IsInitialized = false;

            bool casterRejected = !ApplyTaunt();

            tank.IsInitialized = true;
            monster.IsInitialized = false;

            bool targetRejected = !ApplyTaunt();

            return casterRejected
                && targetRejected
                && IsTauntCleared();
        }

        // 21. 개체별 도발 상태 독립성
        private bool TestIndependentState()
        {
            TestCombatant secondMonster = CreateCombatant(
                "Second Slime",
                CombatTeam.Monster,
                new Vector3(0f, 0f, 2f));

            ApplyTaunt();

            CombatTauntSystem.ApplyTaunt(
                secondTank,
                secondMonster,
                3f);

            CombatTauntSystem.Tick(monster, 1f);

            return monster.CombatState.TauntTargetId
                    == tank.Id
                && secondMonster.CombatState.TauntTargetId
                    == secondTank.Id
                && Mathf.Approximately(
                    monster.CombatState.TauntRemainingTime,
                    4f)
                && Mathf.Approximately(
                    secondMonster.CombatState.TauntRemainingTime,
                    3f);
        }

        // 22. 몬스터의 도발
        private bool TestMonsterTaunt()
        {
            bool applied = CombatTauntSystem.ApplyTaunt(
                monster,
                archer,
                5f);

            ICombatant selected =
                CombatTargetSelector.SelectTarget(
                    archer,
                    combatants);

            return applied
                && selected == monster
                && archer.CombatState.TauntTargetId
                    == monster.Id;
        }

        // 23. 도발 시전자가 멀리 있어도 유지
        private bool TestDistantCaster()
        {
            ApplyTaunt();

            tank.Transform.position =
                new Vector3(100f, 0f, 0f);

            return SelectTarget() == tank;
        }

        // 24. 도발 강제 해제
        private bool TestClearTaunt()
        {
            ApplyTaunt();

            CombatTauntSystem.ClearTaunt(
                monster.CombatState);

            return IsTauntCleared()
                && SelectTarget() == archer;
        }

        // 25. 실제 전투 처리 시스템 연동
        private bool TestProcessorIntegration()
        {
            tank.Transform.position =
                new Vector3(-1f, 0f, 0f);

            ApplyTaunt(2f);

            CombatUnitProcessor.Tick(
                monster,
                combatants,
                0.5f);

            bool attackedTank =
                tank.CombatState.CurrentHealth < 100f;

            bool archerUnharmed =
                Mathf.Approximately(
                    archer.CombatState.CurrentHealth,
                    100f);

            bool timerUpdated =
                Mathf.Approximately(
                    monster.CombatState.TauntRemainingTime,
                    1.5f);

            bool originalTargetPreserved =
                monster.CombatState.CurrentTargetId
                    == archer.Id;

            CombatUnitProcessor.Tick(
                monster,
                combatants,
                2f);

            bool attackedArcher =
                archer.CombatState.CurrentHealth < 100f;

            return attackedTank
                && archerUnharmed
                && timerUpdated
                && originalTargetPreserved
                && attackedArcher
                && IsTauntCleared()
                && SelectTarget() == archer;
        }

        private class TestCombatant : ICombatant
        {
            public string Id { get; }
            public string Name { get; }
            public CombatTeam Team { get; }

            public CombatStats Stats { get; }
            public CombatState CombatState { get; }

            public Transform Transform { get; }

            public bool IsInitialized { get; set; } = true;

            public bool IsDead => CombatState.IsDead;

            public TestCombatant(
                string unitName,
                CombatTeam team,
                Transform transform)
            {
                Id = Guid.NewGuid().ToString();
                Name = unitName;
                Team = team;
                Transform = transform;

                Stats = new CombatStats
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