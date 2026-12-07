using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;
using Guildbound.Systems.Combat;

namespace Guildbound.Tests
{
    public class CombatTauntCastTest : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private CombatRegistry combatRegistry;

        [SerializeField]
        private CombatBattleController battleController;

        [Header("Caster Settings")]
        [SerializeField]
        private int casterIndex = 0;

        [Header("Taunt Settings")]
        [SerializeField]
        private float castDelay = 2f;

        [SerializeField]
        private float tauntRange = 3f;

        [SerializeField]
        private float tauntDuration = 5f;

        private IEnumerator Start()
        {
            if (combatRegistry == null ||
                battleController == null)
            {
                Debug.LogError(
                    "[Taunt Test] Missing references.");

                yield break;
            }

            if (casterIndex < 0 ||
                castDelay < 0f ||
                tauntRange <= 0f ||
                tauntDuration <= 0f)
            {
                Debug.LogError(
                    "[Taunt Test] Invalid settings.");

                yield break;
            }

            // 전투 시작 대기
            while (battleController.BattleState ==
                   CombatBattleState.Waiting)
            {
                yield return null;
            }

            if (battleController.BattleState !=
                CombatBattleState.Fighting)
                yield break;

            ICombatant caster = FindCaster();

            if (caster == null)
            {
                Debug.LogWarning(
                    "[Taunt Test] Caster not found.");

                yield break;
            }

            Debug.Log(
                $"[Taunt Test Ready]\n" +
                $"Caster: {caster.Name}\n" +
                $"Caster ID: {caster.Id}\n" +
                $"Cast Delay: {castDelay:F2}s\n" +
                $"Taunt Range: {tauntRange:F2}\n" +
                $"Taunt Duration: {tauntDuration:F2}s");

            // 지정된 시간만큼 대기
            yield return new WaitForSeconds(castDelay);

            if (battleController.BattleState !=
                CombatBattleState.Fighting)
            {
                Debug.LogWarning(
                    "[Taunt Test] Battle already ended.");

                yield break;
            }

            if (caster.IsDead)
            {
                Debug.LogWarning(
                    "[Taunt Test] Caster is dead.");

                yield break;
            }

            List<ICombatant> affectedTargets =
                CastTaunt(caster);

            if (affectedTargets.Count == 0)
                yield break;

            yield return MonitorTaunt(
                caster,
                affectedTargets);
        }

        private ICombatant FindCaster()
        {
            int currentIndex = 0;

            foreach (ICombatant combatant
                     in combatRegistry.Combatants)
            {
                if (combatant == null)
                    continue;

                if (!combatant.IsInitialized ||
                    combatant.IsDead)
                    continue;

                if (combatant.Team !=
                    CombatTeam.Adventurer)
                    continue;

                if (currentIndex == casterIndex)
                    return combatant;

                currentIndex++;
            }

            return null;
        }

        private List<ICombatant> CastTaunt(
            ICombatant caster)
        {
            List<ICombatant> affectedTargets = new();

            Debug.Log(
                $"[Taunt Cast]\n" +
                $"Caster: {caster.Name}\n" +
                $"Battle Time: " +
                $"{battleController.ElapsedTime:F2}s");

            foreach (ICombatant target
                     in combatRegistry.Combatants)
            {
                if (target == null)
                    continue;

                if (!target.IsInitialized ||
                    target.IsDead)
                    continue;

                if (target.Team == caster.Team)
                    continue;

                float distance =
                    CombatMovement.GetDistance(
                        caster,
                        target);

                if (distance > tauntRange)
                    continue;

                string originalTargetId =
                    target.CombatState.CurrentTargetId;

                bool applied =
                    CombatTauntSystem.ApplyTaunt(
                        caster,
                        target,
                        tauntDuration);

                if (!applied)
                    continue;

                affectedTargets.Add(target);

                Debug.Log(
                    $"[Taunt Applied]\n" +
                    $"Caster: {caster.Name}\n" +
                    $"Target: {target.Name}\n" +
                    $"Target ID: {target.Id}\n" +
                    $"Distance: {distance:F2}\n" +
                    $"Original Target ID: " +
                    $"{originalTargetId}\n" +
                    $"Forced Target ID: " +
                    $"{target.CombatState.TauntTargetId}\n" +
                    $"Duration: {tauntDuration:F2}s");
            }

            Debug.Log(
                $"[Taunt Cast Finished]\n" +
                $"Affected Targets: " +
                $"{affectedTargets.Count}");

            return affectedTargets;
        }

        private IEnumerator MonitorTaunt(
            ICombatant caster,
            List<ICombatant> affectedTargets)
        {
            while (affectedTargets.Count > 0 &&
                   battleController.BattleState ==
                   CombatBattleState.Fighting)
            {
                for (int i = affectedTargets.Count - 1;
                     i >= 0;
                     i--)
                {
                    ICombatant target =
                        affectedTargets[i];

                    if (target.IsDead)
                    {
                        Debug.Log(
                            $"[Taunt Target Dead]\n" +
                            $"Target: {target.Name}\n" +
                            $"Target ID: {target.Id}");

                        affectedTargets.RemoveAt(i);

                        continue;
                    }

                    bool isTaunted =
                        CombatTauntSystem.IsTaunted(
                            target.CombatState);

                    bool sameCaster =
                        target.CombatState.TauntTargetId
                        == caster.Id;

                    if (isTaunted && sameCaster)
                        continue;

                    Debug.Log(
                        $"[Taunt Released]\n" +
                        $"Target: {target.Name}\n" +
                        $"Target ID: {target.Id}\n" +
                        $"Caster Dead: {caster.IsDead}\n" +
                        $"Battle Time: " +
                        $"{battleController.ElapsedTime:F2}s\n" +
                        $"Normal Target ID: " +
                        $"{target.CombatState.CurrentTargetId}");

                    affectedTargets.RemoveAt(i);
                }

                yield return null;
            }

            Debug.Log(
                $"[Taunt Monitor Finished]\n" +
                $"Remaining Monitored Targets: " +
                $"{affectedTargets.Count}\n" +
                $"Battle State: " +
                $"{battleController.BattleState}");
        }
    }
}