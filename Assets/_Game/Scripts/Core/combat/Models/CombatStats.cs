
using System;

namespace Guildbound.Core.Combat
{
    [Serializable]
    public class CombatStats
    {
        public float MaxHealth;
        public float MaxMana;

        public float PhysicalAttack;
        public float MagicAttack;

        public float PhysicalDefense;
        public float MagicDefense;

        public DamageType BasicAttackDamageType = DamageType.Physical;

        public float AttackRange = 1f;
        public float CriticalRate;
        public float AttackSpeed;
        public float MovementSpeed;
        public float Evasion;
    }
}
