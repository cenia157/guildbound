using System;
using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;

namespace Guildbound.Presentation.Adventurers
{
    public class AdventurerController : MonoBehaviour, ICombatant
    {
        [SerializeField]
        private AdventurerData data;

        public AdventurerData Data => data;

        public bool IsInitialized { get; private set; }

        // ICombatant
        public string Id => data.Id;

        public string Name => data.Name;

        public CombatTeam Team => CombatTeam.Adventurer;

        public CombatStats Stats => data.Stats;

        public CombatState CombatState => data.CombatState;

        public Transform Transform => transform;

        public bool IsDead => data.CombatState.IsDead;

        public void Initialize(AdventurerData adventurerData)
        {
            if (IsInitialized)
                throw new InvalidOperationException(
                    "Adventurer is already initialized.");

            if (adventurerData == null)
                throw new ArgumentNullException(
                    nameof(adventurerData));

            data = adventurerData;

            gameObject.name = data.Name;

            IsInitialized = true;
        }
    }
}