using UnityEngine;
using Guildbound.Core.Combat;

namespace Guildbound.Core.Monsters
{
    [CreateAssetMenu(
        fileName = "MonsterConfig",
        menuName = "Guildbound/Monsters/Monster Config")]
    public class MonsterConfig : ScriptableObject
    {
        public string MonsterName;

        [Header("Base Combat Stats")]
        public CombatStats BaseStats = new();
    }
}