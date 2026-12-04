using System.Collections;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Presentation.Combat
{
    public class CombatBattleController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private CombatRegistry combatRegistry;

        [Header("Battle Settings")]
        [SerializeField]
        private float attackRange = 1f;

        [SerializeField]
        private float maxBattleDuration = 120f;

        [Header("Battle Status")]
        [SerializeField]
        private CombatBattleState battleState =
            CombatBattleState.Waiting;

        [SerializeField]
        private float elapsedTime;

        [SerializeField]
        private int aliveAdventurerCount;

        [SerializeField]
        private int aliveMonsterCount;

        public CombatBattleState BattleState => battleState;
        public float ElapsedTime => elapsedTime;

        private IEnumerator Start()
        {
            yield return null;

            StartBattle();
        }

        private void Update()
        {
            if (battleState != CombatBattleState.Fighting)
                return;

            float deltaTime = Time.deltaTime;

            elapsedTime += deltaTime;

            foreach (ICombatant combatant
                in combatRegistry.Combatants)
            {
                CombatUnitProcessor.Tick(
                    combatant,
                    combatRegistry.Combatants,
                    attackRange,
                    deltaTime);
            }

            UpdateAliveCounts();

            CheckBattleResult();
        }

        public void StartBattle()
        {
            if (battleState != CombatBattleState.Waiting)
                return;

            if (combatRegistry == null)
            {
                Debug.LogError(
                    "CombatRegistry is not assigned.");

                return;
            }

            if (!ValidateBattleSettings())
            {
                Debug.LogError(
                    "Invalid battle settings.");

                return;
            }

            UpdateAliveCounts();

            if (aliveAdventurerCount == 0 ||
                aliveMonsterCount == 0)
            {
                Debug.LogWarning(
                    "Cannot start battle. " +
                    "Both teams require living combatants.");

                return;
            }

            elapsedTime = 0f;

            battleState = CombatBattleState.Fighting;

            Debug.Log(
                $"[Battle Started]\n" +
                $"Adventurers: {aliveAdventurerCount}\n" +
                $"Monsters: {aliveMonsterCount}\n" +
                $"Attack Range: {attackRange:F2}");
        }

        private bool ValidateBattleSettings()
        {
            return attackRange > 0f
                && maxBattleDuration > 0f;
        }

        private void UpdateAliveCounts()
        {
            aliveAdventurerCount = 0;
            aliveMonsterCount = 0;

            foreach (ICombatant combatant
                in combatRegistry.Combatants)
            {
                if (combatant == null ||
                    !combatant.IsInitialized ||
                    combatant.IsDead)
                    continue;

                switch (combatant.Team)
                {
                    case CombatTeam.Adventurer:
                        aliveAdventurerCount++;
                        break;

                    case CombatTeam.Monster:
                        aliveMonsterCount++;
                        break;
                }
            }
        }

        private void CheckBattleResult()
        {
            if (aliveAdventurerCount == 0 &&
                aliveMonsterCount == 0)
            {
                EndBattle(CombatBattleState.Draw);
                return;
            }

            if (aliveAdventurerCount == 0)
            {
                EndBattle(CombatBattleState.Defeat);
                return;
            }

            if (aliveMonsterCount == 0)
            {
                EndBattle(CombatBattleState.Victory);
                return;
            }

            if (elapsedTime >= maxBattleDuration)
            {
                EndBattle(CombatBattleState.Draw);
            }
        }

        private void EndBattle(CombatBattleState result)
        {
            battleState = result;

            Debug.Log(
                $"[Battle Ended]\n" +
                $"Result: {battleState}\n" +
                $"Elapsed Time: {elapsedTime:F2}s\n" +
                $"Alive Adventurers: {aliveAdventurerCount}\n" +
                $"Alive Monsters: {aliveMonsterCount}");
        }
    }
}