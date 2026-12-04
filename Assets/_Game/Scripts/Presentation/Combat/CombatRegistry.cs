using System;
using System.Collections.Generic;
using UnityEngine;

namespace Guildbound.Presentation.Combat
{
    public class CombatRegistry : MonoBehaviour
    {
        private readonly List<ICombatant> combatants = new();

        public IReadOnlyList<ICombatant> Combatants
            => combatants;

        public int Count => combatants.Count;

        public void Register(ICombatant combatant)
        {
            if (combatant == null)
                throw new ArgumentNullException(
                    nameof(combatant));

            if (!combatant.IsInitialized)
                throw new InvalidOperationException(
                    "Combatant is not initialized.");

            if (combatants.Contains(combatant))
                return;

            combatants.Add(combatant);
        }

        public void Unregister(ICombatant combatant)
        {
            if (combatant == null)
                return;

            combatants.Remove(combatant);
        }

        public void Clear()
        {
            combatants.Clear();
        }
    }
}