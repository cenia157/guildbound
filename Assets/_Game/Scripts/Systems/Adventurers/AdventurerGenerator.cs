
using System;
using Guildbound.Core.Adventurers;
using Guildbound.Core.Combat;
using Random = UnityEngine.Random;

namespace Guildbound.Systems.Adventurers
{
    public static class AdventurerGenerator
    {
        public static AdventurerData Generate(
            AdventurerRaceConfig raceConfig,
            AdventurerNameConfig nameConfig)
        {
            // 설정 데이터 검증
            if (raceConfig == null)
                throw new ArgumentNullException(nameof(raceConfig));

            if (nameConfig == null)
                throw new ArgumentNullException(nameof(nameConfig));

            if (raceConfig.Race != nameConfig.Race)
                throw new ArgumentException("Race config mismatch.");

            // 기본 정보 생성
            AdventurerData adventurer = new();

            adventurer.Id = Guid.NewGuid().ToString();
            adventurer.Race = raceConfig.Race;
            adventurer.Gender = (AdventurerGender)Random.Range(0, 2);
            adventurer.Age = Random.Range(18, 31);
            adventurer.Class = AdventurerClass.None;
            adventurer.State = AdventurerState.Idle;

            // 이름 생성
            var (firstName, familyName) =
                AdventurerNameGenerator.Generate(
                    nameConfig, adventurer.Gender);

            adventurer.FirstName = firstName;
            adventurer.FamilyName = familyName;

            // 잠재력 생성
            adventurer.Potential =
                GenerateAbility(raceConfig.PotentialRange);

            // 초기 어빌리티 생성
            adventurer.Ability =
                GenerateAbility(raceConfig.InitialAbilityRange);

            // 잠재력 초과 방지
            ClampAbility(
                adventurer.Ability,
                adventurer.Potential);

            // 초기 전투 능력치 계산
            adventurer.Stats =
                CalculateInitialCombatStats(adventurer.Ability);

            // 현재 HP 및 MP 초기화
            adventurer.CombatState = new CombatState
            {
                CurrentHealth = adventurer.Stats.MaxHealth,
                CurrentMana = adventurer.Stats.MaxMana
            };

            return adventurer;
        }

        private static AdventurerAbility GenerateAbility(
            AdventurerAbilityRange range)
        {
            return new AdventurerAbility
            {
                Health = Roll(range.Health),
                Mana = Roll(range.Mana),
                Strength = Roll(range.Strength),
                Intelligence = Roll(range.Intelligence),
                AttackSpeed = Roll(range.AttackSpeed),
                MovementSpeed = Roll(range.MovementSpeed),
                Evasion = Roll(range.Evasion)
            };
        }

        private static float Roll(FloatRange range)
        {
            if (range.Min > range.Max)
            {
                throw new ArgumentException(
                    "Minimum value exceeds maximum value.");
            }

            return Random.Range(range.Min, range.Max);
        }

        private static void ClampAbility(
            AdventurerAbility ability,
            AdventurerAbility potential)
        {
            ability.Health =
                Math.Min(ability.Health, potential.Health);

            ability.Mana =
                Math.Min(ability.Mana, potential.Mana);

            ability.Strength =
                Math.Min(ability.Strength, potential.Strength);

            ability.Intelligence =
                Math.Min(ability.Intelligence, potential.Intelligence);

            ability.AttackSpeed =
                Math.Min(ability.AttackSpeed, potential.AttackSpeed);

            ability.MovementSpeed =
                Math.Min(ability.MovementSpeed, potential.MovementSpeed);

            ability.Evasion =
                Math.Min(ability.Evasion, potential.Evasion);
        }

        private static CombatStats CalculateInitialCombatStats(
            AdventurerAbility ability)
        {
            return new CombatStats
            {
                MaxHealth = ability.Health,
                MaxMana = ability.Mana,

                PhysicalAttack = ability.Strength,
                MagicAttack = ability.Intelligence,

                PhysicalDefense = 0f,
                MagicDefense = 0f,

                BasicAttackDamageType = DamageType.Physical,

                AttackRange = 1f,
                CriticalRate = 0f,
                AttackSpeed = ability.AttackSpeed,
                MovementSpeed = ability.MovementSpeed,
                Evasion = ability.Evasion
            };
        }
    }
}
