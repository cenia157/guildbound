using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;

namespace Guildbound.Systems.Combat
{
    public static class CombatTauntSystem
    {
        public static bool ApplyTaunt(
            ICombatant caster,
            ICombatant target,
            float duration)
        {
            if (caster == null || target == null)
                return false;

            if (!caster.IsInitialized || !target.IsInitialized)
                return false;

            if (caster.IsDead || target.IsDead)
                return false;

            if (caster == target || caster.Team == target.Team)
                return false;

            if (string.IsNullOrEmpty(caster.Id))
                return false;

            if (duration <= 0f ||
                float.IsNaN(duration) ||
                float.IsInfinity(duration))
                return false;

            target.CombatState.TauntTargetId = caster.Id;
            target.CombatState.TauntRemainingTime = duration;

            return true;
        }

        public static void Tick(
            ICombatant combatant,
            float deltaTime)
        {
            if (combatant == null || !combatant.IsInitialized)
                return;

            CombatState state = combatant.CombatState;

            if (combatant.IsDead)
            {
                ClearTaunt(state);
                return;
            }

            if (!IsTaunted(state))
            {
                ClearTaunt(state);
                return;
            }

            if (deltaTime <= 0f ||
                float.IsNaN(deltaTime) ||
                float.IsInfinity(deltaTime))
                return;

            state.TauntRemainingTime = Mathf.Max(
                0f,
                state.TauntRemainingTime - deltaTime);

            if (state.TauntRemainingTime <= 0f)
            {
                ClearTaunt(state);
            }
        }

        public static ICombatant GetTauntTarget(
            ICombatant combatant,
            IReadOnlyList<ICombatant> combatants)
        {
            if (combatant == null || combatants == null)
                return null;

            if (!combatant.IsInitialized || combatant.IsDead)
                return null;

            CombatState state = combatant.CombatState;

            if (!IsTaunted(state))
                return null;

            foreach (ICombatant candidate in combatants)
            {
                if (candidate == null)
                    continue;

                if (candidate == combatant)
                    continue;

                if (!candidate.IsInitialized)
                    continue;

                if (candidate.IsDead)
                    continue;

                if (candidate.Team == combatant.Team)
                    continue;

                if (candidate.Id == state.TauntTargetId)
                    return candidate;
            }

            ClearTaunt(state);

            return null;
        }

        public static bool IsTaunted(CombatState state)
        {
            if (state == null)
                return false;

            return !string.IsNullOrEmpty(state.TauntTargetId)
                && state.TauntRemainingTime > 0f;
        }

        public static void ClearTaunt(CombatState state)
        {
            if (state == null)
                return;

            state.TauntTargetId = null;
            state.TauntRemainingTime = 0f;
        }
    }
}