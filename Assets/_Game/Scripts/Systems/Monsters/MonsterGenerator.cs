
using System;
using Guildbound.Core.Combat;
using Guildbound.Core.Monsters;

namespace Guildbound.Systems.Monsters
{
    public static class MonsterGenerator
    {
        public static MonsterData Generate(MonsterConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            MonsterData monster = new();

            monster.Id = Guid.NewGuid().ToString();
            monster.Name = config.MonsterName;

            monster.Stats = CopyCombatStats(config.BaseStats);

            monster.CombatState = new CombatState
            {
                CurrentHealth = monster.Stats.MaxHealth,
                CurrentMana = monster.Stats.MaxMana
            };

            return monster;
        }

        private static CombatStats CopyCombatStats(
            CombatStats source)
        {
            return new CombatStats
            {
                MaxHealth = source.MaxHealth,
                MaxMana = source.MaxMana,

                PhysicalAttack = source.PhysicalAttack,
                MagicAttack = source.MagicAttack,

                PhysicalDefense = source.PhysicalDefense,
                MagicDefense = source.MagicDefense,

                BasicAttackDamageType = source.BasicAttackDamageType,

                AttackRange = source.AttackRange,
                CriticalRate = source.CriticalRate,
                AttackSpeed = source.AttackSpeed,
                MovementSpeed = source.MovementSpeed,
                Evasion = source.Evasion
            };
        }
    }
}
