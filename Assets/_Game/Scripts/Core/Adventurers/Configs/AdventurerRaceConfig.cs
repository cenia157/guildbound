using UnityEngine;

namespace Guildbound.Core.Adventurers
{
    [CreateAssetMenu(
        fileName = "AdventurerRaceConfig",
        menuName = "Guildbound/Adventurers/Race Config")]
    public class AdventurerRaceConfig : ScriptableObject
    {
        public AdventurerRace Race;

        [Header("Initial Ability Range")]
        public AdventurerAbilityRange InitialAbilityRange = new();

        [Header("Potential Range")]
        public AdventurerAbilityRange PotentialRange = new();
    }
}