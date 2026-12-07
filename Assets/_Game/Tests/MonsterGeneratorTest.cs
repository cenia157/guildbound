using System.Text;
using System.Collections.Generic;
using UnityEngine;
using Guildbound.Core.Monsters;
using Guildbound.Systems.Monsters;

namespace Guildbound.Tests
{
    public class MonsterGeneratorTest : MonoBehaviour
    {
        [SerializeField]
        private MonsterConfig monsterConfig;

        [SerializeField]
        private int generateCount = 5;

        private void Start()
        {
            List<MonsterData> monsters = new();
            HashSet<string> ids = new();

            for (int i = 0; i < generateCount; i++)
            {
                MonsterData monster =
                    MonsterGenerator.Generate(monsterConfig);

                monsters.Add(monster);

                Debug.Assert(
                    ids.Add(monster.Id),
                    "Duplicate monster ID detected.");

                Debug.Assert(
                    Mathf.Approximately(
                        monster.Stats.AttackRange,
                        monsterConfig.BaseStats.AttackRange),
                    "Monster attack range was not copied correctly.");

                PrintMonster(monster);
            }

            if (monsters.Count >= 2)
            {
                TestIndependence(monsters[0], monsters[1]);
            }
        }

        private void PrintMonster(MonsterData monster)
        {
            StringBuilder sb = new();

            sb.AppendLine("===== Monster =====");
            sb.AppendLine($"ID: {monster.Id}");
            sb.AppendLine($"Name: {monster.Name}");

            sb.AppendLine("\n===== Combat Stats =====");
            sb.AppendLine($"MaxHealth: {monster.Stats.MaxHealth:F2}");
            sb.AppendLine($"MaxMana: {monster.Stats.MaxMana:F2}");
            sb.AppendLine($"PhysicalAttack: {monster.Stats.PhysicalAttack:F2}");
            sb.AppendLine($"MagicAttack: {monster.Stats.MagicAttack:F2}");
            sb.AppendLine($"AttackRange: {monster.Stats.AttackRange:F2}");
            sb.AppendLine($"CriticalRate: {monster.Stats.CriticalRate:P2}");
            sb.AppendLine($"AttackSpeed: {monster.Stats.AttackSpeed:F2}");
            sb.AppendLine($"MovementSpeed: {monster.Stats.MovementSpeed:F2}");
            sb.AppendLine($"Evasion: {monster.Stats.Evasion:P2}");

            sb.AppendLine("\n===== Combat State =====");
            sb.AppendLine($"CurrentHealth: {monster.CombatState.CurrentHealth:F2}");
            sb.AppendLine($"CurrentMana: {monster.CombatState.CurrentMana:F2}");
            sb.AppendLine($"IsDead: {monster.CombatState.IsDead}");

            Debug.Log(sb.ToString());
        }

        private void TestIndependence(
            MonsterData first,
            MonsterData second)
        {
            float originalAttack = second.Stats.PhysicalAttack;
            float originalHealth = second.CombatState.CurrentHealth;
            float originalAttackRange = second.Stats.AttackRange;

            float configAttack = monsterConfig.BaseStats.PhysicalAttack;
            float configAttackRange = monsterConfig.BaseStats.AttackRange;

            first.Stats.PhysicalAttack += 10f;
            first.CombatState.CurrentHealth -= 10f;
            first.Stats.AttackRange += 3f;

            bool statsIndependent =
                second.Stats.PhysicalAttack == originalAttack;

            bool stateIndependent =
                second.CombatState.CurrentHealth == originalHealth;

            bool attackRangeIndependent =
                Mathf.Approximately(
                    second.Stats.AttackRange,
                    originalAttackRange);

            bool configUnchanged =
                monsterConfig.BaseStats.PhysicalAttack == configAttack;

            bool configAttackRangeUnchanged =
                Mathf.Approximately(
                    monsterConfig.BaseStats.AttackRange,
                    configAttackRange);

            Debug.Log(
                "===== Independence Test =====\n" +
                $"CombatStats: {statsIndependent}\n" +
                $"CombatState: {stateIndependent}\n" +
                $"AttackRange: {attackRangeIndependent}\n" +
                $"Config Unchanged: {configUnchanged}\n" +
                $"Config AttackRange Unchanged: {configAttackRangeUnchanged}");

            Debug.Assert(statsIndependent, "CombatStats is shared.");
            Debug.Assert(stateIndependent, "CombatState is shared.");
            Debug.Assert(attackRangeIndependent, "AttackRange is shared.");
            Debug.Assert(configUnchanged, "MonsterConfig was modified.");
            Debug.Assert(
                configAttackRangeUnchanged,
                "MonsterConfig attack range was modified.");
        }
    }
}