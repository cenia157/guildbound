using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Systems.Adventurers;
using Guildbound.Presentation.Adventurers;

namespace Guildbound.Tests
{
    public class AdventurerSpawnerTest : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private AdventurerSpawner spawner;

        [SerializeField]
        private AdventurerRaceConfig raceConfig;

        [SerializeField]
        private AdventurerNameConfig nameConfig;

        [Header("Spawn Settings")]
        [SerializeField]
        private int generateCount = 5;

        [SerializeField]
        private float spacing = 1.5f;

        [SerializeField]
        private float spawnX = -2f;

        [Header("Attack Range Test Settings")]
        [SerializeField]
        private int rangedCount = 2;

        [SerializeField]
        private float meleeAttackRange = 1f;

        [SerializeField]
        private float rangedAttackRange = 4f;

        private void Start()
        {
            int actualRangedCount =
                Mathf.Clamp(rangedCount, 0, generateCount);

            int meleeCount =
                generateCount - actualRangedCount;

            for (int i = 0; i < generateCount; i++)
            {
                AdventurerData data =
                    AdventurerGenerator.Generate(
                        raceConfig, nameConfig);

                bool isRanged = i >= meleeCount;

                data.Stats.AttackRange = isRanged
                    ? rangedAttackRange
                    : meleeAttackRange;

                float z =
                    (i - (generateCount - 1) / 2f) * spacing;

                Vector3 position =
                    new Vector3(spawnX, 0f, z);

                AdventurerController adventurer =
                    spawner.Spawn(data, position);

                string attackType =
                    isRanged ? "Ranged" : "Melee";

                Debug.Log(
                    $"Spawned: {adventurer.Data.Name} " +
                    $"at {position}\n" +
                    $"Attack Type: {attackType}\n" +
                    $"Attack Range: {data.Stats.AttackRange:F2}");
            }
        }
    }
}