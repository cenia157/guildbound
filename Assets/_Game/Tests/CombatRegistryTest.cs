using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;

namespace Guildbound.Tests
{
    public class CombatRegistryTest : MonoBehaviour
    {
        [SerializeField]
        private CombatRegistry combatRegistry;

        [SerializeField]
        private int expectedAdventurerCount = 5;

        [SerializeField]
        private int expectedMonsterCount = 5;

        private IEnumerator Start()
        {
            // 다른 SpawnerTest의 Start() 완료 대기
            yield return null;

            TestRegistration();
            TestDuplicateRegistration();
        }

        private void TestRegistration()
        {
            int adventurerCount = 0;
            int monsterCount = 0;

            bool allInitialized = true;
            bool uniqueIds = true;

            HashSet<string> ids = new();

            foreach (ICombatant combatant
                     in combatRegistry.Combatants)
            {
                if (!combatant.IsInitialized)
                {
                    allInitialized = false;
                    continue;
                }

                switch (combatant.Team)
                {
                    case CombatTeam.Adventurer:
                        adventurerCount++;
                        break;

                    case CombatTeam.Monster:
                        monsterCount++;
                        break;
                }

                if (!ids.Add(combatant.Id))
                    uniqueIds = false;

                Debug.Log(
                    $"[Combatant] " +
                    $"Name: {combatant.Name}, " +
                    $"Team: {combatant.Team}, " +
                    $"HP: {combatant.CombatState.CurrentHealth:F2}, " +
                    $"IsDead: {combatant.IsDead}");
            }

            int expectedTotal =
                expectedAdventurerCount + expectedMonsterCount;

            Debug.Log(
                $"[CombatRegistry Test]\n" +
                $"Total Count: {combatRegistry.Count}\n" +
                $"Adventurer Count: {adventurerCount}\n" +
                $"Monster Count: {monsterCount}\n" +
                $"All Initialized: {allInitialized}\n" +
                $"Unique IDs: {uniqueIds}");

            Debug.Assert(
                combatRegistry.Count == expectedTotal,
                "Total count mismatch.");

            Debug.Assert(
                adventurerCount == expectedAdventurerCount,
                "Adventurer count mismatch.");

            Debug.Assert(
                monsterCount == expectedMonsterCount,
                "Monster count mismatch.");

            Debug.Assert(
                allInitialized,
                "Uninitialized combatant detected.");

            Debug.Assert(
                uniqueIds,
                "Duplicate combatant ID detected.");
        }

        private void TestDuplicateRegistration()
        {
            if (combatRegistry.Count == 0)
            {
                Debug.LogError(
                    "No combatants available for duplicate test.");

                return;
            }

            int beforeCount = combatRegistry.Count;

            ICombatant combatant =
                combatRegistry.Combatants[0];

            combatRegistry.Register(combatant);

            int afterCount = combatRegistry.Count;

            bool passed = beforeCount == afterCount;

            Debug.Log(
                $"[Duplicate Registration Test]\n" +
                $"Before Count: {beforeCount}\n" +
                $"After Count: {afterCount}\n" +
                $"Passed: {passed}");

            Debug.Assert(
                passed,
                "Duplicate registration detected.");
        }
    }
}