
using System.Text;
using UnityEngine;
using Guildbound.Core.Adventurers;
using Guildbound.Core.Combat;
using Guildbound.Systems.Adventurers;

namespace Guildbound.Tests
{
    public class AdventurerGeneratorTest : MonoBehaviour
    {
        [SerializeField]
        private AdventurerRaceConfig raceConfig;

        [SerializeField]
        private AdventurerNameConfig nameConfig;

        [SerializeField]
        private int generateCount = 5;

        private void Start()
        {
            for (int i = 0; i < generateCount; i++)
            {
                AdventurerData adventurer =
                    AdventurerGenerator.Generate(
                        raceConfig, nameConfig);

                Debug.Assert(
                    Mathf.Approximately(
                        adventurer.Stats.AttackRange, 1f),
                    "Invalid initial adventurer attack range.");

                Debug.Assert(
                    adventurer.Stats.BasicAttackDamageType ==
                    DamageType.Physical,
                    "Invalid initial adventurer attack damage type.");

                PrintAdventurer(adventurer);
            }
        }

        private void PrintAdventurer(AdventurerData adventurer)
        {
            StringBuilder sb = new();

            sb.AppendLine("===== Adventurer =====");
            sb.AppendLine($"ID: {adventurer.Id}");
            sb.AppendLine($"Name: {adventurer.Name}");
            sb.AppendLine($"Race: {adventurer.Race}");
            sb.AppendLine($"Gender: {adventurer.Gender}");
            sb.AppendLine($"Age: {adventurer.Age}");
            sb.AppendLine($"Class: {adventurer.Class}");
            sb.AppendLine($"State: {adventurer.State}");

            sb.AppendLine("\n===== Ability / Potential =====");

            AppendStat(sb, "Health",
                adventurer.Ability.Health,
                adventurer.Potential.Health);

            AppendStat(sb, "Mana",
                adventurer.Ability.Mana,
                adventurer.Potential.Mana);

            AppendStat(sb, "Strength",
                adventurer.Ability.Strength,
                adventurer.Potential.Strength);

            AppendStat(sb, "Intelligence",
                adventurer.Ability.Intelligence,
                adventurer.Potential.Intelligence);

            AppendStat(sb, "AttackSpeed",
                adventurer.Ability.AttackSpeed,
                adventurer.Potential.AttackSpeed);

            AppendStat(sb, "MovementSpeed",
                adventurer.Ability.MovementSpeed,
                adventurer.Potential.MovementSpeed);

            AppendStat(sb, "Evasion",
                adventurer.Ability.Evasion,
                adventurer.Potential.Evasion);

            sb.AppendLine("\n===== Combat Stats =====");
            sb.AppendLine($"MaxHealth: {adventurer.Stats.MaxHealth:F2}");
            sb.AppendLine($"MaxMana: {adventurer.Stats.MaxMana:F2}");
            sb.AppendLine($"PhysicalAttack: {adventurer.Stats.PhysicalAttack:F2}");
            sb.AppendLine($"MagicAttack: {adventurer.Stats.MagicAttack:F2}");
            sb.AppendLine($"BasicAttackDamageType: {adventurer.Stats.BasicAttackDamageType}");
            sb.AppendLine($"AttackRange: {adventurer.Stats.AttackRange:F2}");
            sb.AppendLine($"CriticalRate: {adventurer.Stats.CriticalRate:P2}");
            sb.AppendLine($"AttackSpeed: {adventurer.Stats.AttackSpeed:F2}");
            sb.AppendLine($"MovementSpeed: {adventurer.Stats.MovementSpeed:F2}");
            sb.AppendLine($"Evasion: {adventurer.Stats.Evasion:P2}");

            sb.AppendLine("\n===== Combat State =====");
            sb.AppendLine($"CurrentHealth: {adventurer.CombatState.CurrentHealth:F2}");
            sb.AppendLine($"CurrentMana: {adventurer.CombatState.CurrentMana:F2}");
            sb.AppendLine($"IsDead: {adventurer.CombatState.IsDead}");

            Debug.Log(sb.ToString());
        }

        private void AppendStat(
            StringBuilder sb,
            string name,
            float ability,
            float potential)
        {
            sb.AppendLine(
                $"{name}: {ability:F2} / {potential:F2}");
        }
    }
}
