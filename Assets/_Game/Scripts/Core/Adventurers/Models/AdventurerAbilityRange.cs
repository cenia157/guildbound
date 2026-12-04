using System;

namespace Guildbound.Core.Adventurers
{
    [Serializable]
    public class AdventurerAbilityRange
    {
        public FloatRange Health;
        public FloatRange Mana;
        public FloatRange Strength;
        public FloatRange Intelligence;
        public FloatRange AttackSpeed;
        public FloatRange MovementSpeed;
        public FloatRange Evasion;
    }
}