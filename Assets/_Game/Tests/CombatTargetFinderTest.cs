using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatTargetFinderTest : MonoBehaviour
    {
        [SerializeField]
        private CombatRegistry combatRegistry;

        private IEnumerator Start()
        {
            yield return null;

            TestNearestEnemy();
            TestDeadEnemy();
            TestNoLivingEnemies();
            TestDeadAttacker();
        }

        private void TestNearestEnemy()
        {
            foreach (ICombatant attacker
                     in combatRegistry.Combatants)
            {
                ICombatant target =
                    CombatTargetFinder.FindNearestEnemy(
                        attacker,
                        combatRegistry.Combatants);

                bool passed =
                    target != null &&
                    target != attacker &&
                    target.Team != attacker.Team &&
                    !target.IsDead;

                if (passed)
                {
                    float targetDistance =
                        GetDistance(attacker, target);

                    foreach (ICombatant candidate
                             in combatRegistry.Combatants)
                    {
                        if (!candidate.IsInitialized ||
                            candidate.Team == attacker.Team ||
                            candidate.IsDead)
                            continue;

                        if (GetDistance(attacker, candidate)
                            < targetDistance)
                        {
                            passed = false;
                            break;
                        }
                    }
                }

                Debug.Log(
                    $"[Nearest Enemy Test] " +
                    $"{attacker.Name} " +
                    $"({attacker.Transform.position}) -> " +
                    $"{target?.Name ?? "None"} " +
                    $"({target?.Transform.position}) | " +
                    $"Passed: {passed}");

                Debug.Assert(
                    passed,
                    "Nearest enemy test failed.");
            }
        }

        private void TestDeadEnemy()
        {
            ICombatant attacker = GetAdventurer();

            if (attacker == null)
            {
                Debug.LogError("No adventurer found.");
                return;
            }

            ICombatant firstTarget =
                CombatTargetFinder.FindNearestEnemy(
                    attacker,
                    combatRegistry.Combatants);

            if (firstTarget == null)
            {
                Debug.LogError("No enemy found.");
                return;
            }

            float originalHealth =
                firstTarget.CombatState.CurrentHealth;

            firstTarget.CombatState.CurrentHealth = 0f;

            try
            {
                ICombatant newTarget =
                    CombatTargetFinder.FindNearestEnemy(
                        attacker,
                        combatRegistry.Combatants);

                bool passed =
                    newTarget != null &&
                    newTarget != firstTarget &&
                    newTarget.Team != attacker.Team &&
                    !newTarget.IsDead;

                Debug.Log(
                    $"[Dead Enemy Test] " +
                    $"Previous: {firstTarget.Transform.position}, " +
                    $"New: {newTarget?.Transform.position}, " +
                    $"Passed: {passed}");

                Debug.Assert(
                    passed,
                    "Dead enemy exclusion test failed.");
            }
            finally
            {
                firstTarget.CombatState.CurrentHealth =
                    originalHealth;
            }
        }

        private void TestNoLivingEnemies()
        {
            ICombatant attacker = GetAdventurer();

            if (attacker == null)
            {
                Debug.LogError("No adventurer found.");
                return;
            }

            Dictionary<ICombatant, float> originalHealths =
                new();

            try
            {
                foreach (ICombatant combatant
                         in combatRegistry.Combatants)
                {
                    if (combatant.Team == attacker.Team)
                        continue;

                    originalHealths.Add(
                        combatant,
                        combatant.CombatState.CurrentHealth);

                    combatant.CombatState.CurrentHealth = 0f;
                }

                ICombatant target =
                    CombatTargetFinder.FindNearestEnemy(
                        attacker,
                        combatRegistry.Combatants);

                bool passed =
                    originalHealths.Count > 0 &&
                    target == null;

                Debug.Log(
                    $"[No Living Enemies Test] " +
                    $"Target: {target?.Name ?? "None"}, " +
                    $"Passed: {passed}");

                Debug.Assert(
                    passed,
                    "No living enemies test failed.");
            }
            finally
            {
                foreach (var entry in originalHealths)
                {
                    entry.Key.CombatState.CurrentHealth =
                        entry.Value;
                }
            }
        }

        private void TestDeadAttacker()
        {
            ICombatant attacker = GetAdventurer();

            if (attacker == null)
            {
                Debug.LogError("No adventurer found.");
                return;
            }

            float originalHealth =
                attacker.CombatState.CurrentHealth;

            attacker.CombatState.CurrentHealth = 0f;

            try
            {
                ICombatant target =
                    CombatTargetFinder.FindNearestEnemy(
                        attacker,
                        combatRegistry.Combatants);

                bool passed = target == null;

                Debug.Log(
                    $"[Dead Attacker Test] " +
                    $"Target: {target?.Name ?? "None"}, " +
                    $"Passed: {passed}");

                Debug.Assert(
                    passed,
                    "Dead attacker test failed.");
            }
            finally
            {
                attacker.CombatState.CurrentHealth =
                    originalHealth;
            }
        }

        private ICombatant GetAdventurer()
        {
            foreach (ICombatant combatant
                     in combatRegistry.Combatants)
            {
                if (combatant.IsInitialized &&
                    combatant.Team == CombatTeam.Adventurer &&
                    !combatant.IsDead)
                {
                    return combatant;
                }
            }

            return null;
        }

        private float GetDistance(
            ICombatant first,
            ICombatant second)
        {
            Vector3 offset =
                first.Transform.position -
                second.Transform.position;

            offset.y = 0f;

            return offset.magnitude;
        }
    }
}