
using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Core.Combat;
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

        [Header("Attack Damage Type Test Settings")]
        [SerializeField]
        private int magicalRangedCount = 1;

        private void Start()
        {
            int actualRangedCount =
                Mathf.Clamp(rangedCount, 0, generateCount);

            int actualMagicalRangedCount =
                Mathf.Clamp(
                    magicalRangedCount,
                    0,
                    actualRangedCount);

            int meleeCount =
                generateCount - actualRangedCount;

            int physicalRangedCount =
                actualRangedCount - actualMagicalRangedCount;

            Debug.Log(
                "[Adventurer Spawn Settings]\n" +
                $"Melee Physical: {meleeCount}\n" +
                $"Ranged Physical: {physicalRangedCount}\n" +
                $"Ranged Magical: {actualMagicalRangedCount}");

            for (int i = 0; i < generateCount; i++)
            {
                AdventurerData data =
                    AdventurerGenerator.Generate(
                        raceConfig, nameConfig);

                // 근거리 / 원거리 구분
                bool isRanged =
                    i >= meleeCount;

                // 물리 / 마법 공격 구분
                bool isMagical =
                    isRanged &&
                    i >= meleeCount + physicalRangedCount;

                // 공격 범위 설정
                data.Stats.AttackRange = isRanged
                    ? rangedAttackRange
                    : meleeAttackRange;

                // 기본 공격 유형 설정
                data.Stats.BasicAttackDamageType = isMagical
                    ? DamageType.Magical
                    : DamageType.Physical;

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
                    $"Damage Type: {data.Stats.BasicAttackDamageType}\n" +
                    $"Attack Range: {data.Stats.AttackRange:F2}\n" +
                    $"Physical Attack: {data.Stats.PhysicalAttack:F2}\n" +
                    $"Magic Attack: {data.Stats.MagicAttack:F2}");
            }
        }
    }
}
