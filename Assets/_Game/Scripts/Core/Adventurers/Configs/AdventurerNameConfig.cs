using UnityEngine;

namespace Guildbound.Core.Adventurers
{
    [CreateAssetMenu(
        fileName = "AdventurerNameConfig",
        menuName = "Guildbound/Adventurers/Name Config")]
    public class AdventurerNameConfig : ScriptableObject
    {
        public AdventurerRace Race;

        [Header("First Names")]
        public string[] MaleNames;
        public string[] FemaleNames;

        [Header("Family Names")]
        public string[] FamilyNames;
    }
}