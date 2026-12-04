using System;
using UnityEngine;
using Guildbound.Core.Monsters;
using Guildbound.Presentation.Combat;

namespace Guildbound.Presentation.Monsters
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField]
        private MonsterController monsterPrefab;

        [SerializeField]
        private Transform spawnParent;

        [SerializeField]
        private CombatRegistry combatRegistry;

        public MonsterController Spawn(
            MonsterData data,
            Vector3 position)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (monsterPrefab == null)
                throw new InvalidOperationException(
                    "Monster prefab is not assigned.");

            if (combatRegistry == null)
                throw new InvalidOperationException(
                    "CombatRegistry is not assigned.");

            MonsterController monster = Instantiate(
                monsterPrefab,
                position,
                Quaternion.identity,
                spawnParent);

            monster.Initialize(data);

            combatRegistry.Register(monster);

            return monster;
        }
    }
}