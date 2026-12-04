using System;
using Guildbound.Core.Combat;

namespace Guildbound.Core.Monsters
{
    [Serializable]
    public class MonsterData
    {
        public string Id;
        public string Name;

        public CombatStats Stats = new();
        public CombatState CombatState = new();
    }
}