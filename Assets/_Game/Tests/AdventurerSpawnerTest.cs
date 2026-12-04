using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Systems.Adventurers;
using Guildbound.Presentation.Adventurers;

namespace Guildbound.Tests
{
    public class AdventurerSpawnerTest : MonoBehaviour
    {
        [SerializeField]
        private AdventurerSpawner spawner;

        [SerializeField]
        private AdventurerRaceConfig raceConfig;

        [SerializeField]
        private AdventurerNameConfig nameConfig;

        [SerializeField]
        private int generateCount = 5;

        [SerializeField]
        private float spacing = 1.5f;

        [SerializeField]
        private float spawnX = -2f;

        private void Start()
        {
            for (int i = 0; i < generateCount; i++)
            {
                AdventurerData data =
                    AdventurerGenerator.Generate(
                        raceConfig, nameConfig);

                float z =
                    (i - (generateCount - 1) / 2f) * spacing;

                Vector3 position =
                    new Vector3(spawnX, 0f, z);

                AdventurerController adventurer =
                    spawner.Spawn(data, position);

                Debug.Log(
                    $"Spawned: {adventurer.Data.Name} " +
                    $"at {position}");
            }
        }
    }
}