using UnityEngine;
using Guildbound.Core.Monsters;
using Guildbound.Systems.Monsters;
using Guildbound.Presentation.Monsters;

namespace Guildbound.Tests
{
    public class MonsterSpawnerTest : MonoBehaviour
    {
        [SerializeField]
        private MonsterSpawner spawner;

        [SerializeField]
        private MonsterConfig monsterConfig;

        [SerializeField]
        private int generateCount = 5;

        [SerializeField]
        private float spacing = 1.5f;

        [SerializeField]
        private float spawnX = 2f;

        private void Start()
        {
            for (int i = 0; i < generateCount; i++)
            {
                MonsterData data =
                    MonsterGenerator.Generate(monsterConfig);

                float z =
                    (i - (generateCount - 1) / 2f) * spacing;

                Vector3 position =
                    new Vector3(spawnX, 0f, z);

                MonsterController monster =
                    spawner.Spawn(data, position);

                Debug.Log(
                    $"Spawned: {monster.Data.Name} " +
                    $"at {position}");
            }
        }
    }
}