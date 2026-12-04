using System;
using Guildbound.Core.Combat;

namespace Guildbound.Core.Adventurers
{
    [Serializable]
    public class AdventurerData
    {
        // 기본 정보
        public string Id;
        public string FirstName;
        public string FamilyName;
        public int Age;

        public string Name => $"{FirstName} {FamilyName}";

        public AdventurerGender Gender;
        public AdventurerRace Race;
        public AdventurerClass Class;
        public AdventurerState State;

        // 현재 어빌리티 및 잠재력
        public AdventurerAbility Ability = new();
        public AdventurerAbility Potential = new();

        // 전투 능력치 및 상태
        public CombatStats Stats = new();
        public CombatState CombatState = new();
    }
}