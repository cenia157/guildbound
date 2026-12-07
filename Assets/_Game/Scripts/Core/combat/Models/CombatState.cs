using System;

namespace Guildbound.Core.Combat
{
    [Serializable]
    public class CombatState
    {
        public float CurrentHealth;
        public float CurrentMana;
        public float AttackCooldown;

        public string CurrentTargetId;

        public string TauntTargetId;
        public float TauntRemainingTime;

        public bool IsDead => CurrentHealth <= 0f;
    }
}