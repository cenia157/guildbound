using System;
using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Presentation.Combat;

namespace Guildbound.Presentation.Adventurers
{
    public class AdventurerSpawner : MonoBehaviour
    {
        [SerializeField]
        private AdventurerController adventurerPrefab;

        [SerializeField]
        private Transform spawnParent;

        [SerializeField]
        private CombatRegistry combatRegistry;

        public AdventurerController Spawn(
            AdventurerData data,
            Vector3 position)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (adventurerPrefab == null)
                throw new InvalidOperationException(
                    "Adventurer prefab is not assigned.");

            if (combatRegistry == null)
                throw new InvalidOperationException(
                    "CombatRegistry is not assigned.");

            AdventurerController adventurer = Instantiate(
                adventurerPrefab,
                position,
                Quaternion.identity,
                spawnParent);

            adventurer.Initialize(data);

            combatRegistry.Register(adventurer);

            return adventurer;
        }
    }
}