using System;

namespace Guildbound.Core.Combat
{
    [Serializable]
    public class CombatState
    {
        public float CurrentHealth;
        public float CurrentMana;

        public float AttackCooldown;

        public bool IsDead => CurrentHealth <= 0f;
    }
}