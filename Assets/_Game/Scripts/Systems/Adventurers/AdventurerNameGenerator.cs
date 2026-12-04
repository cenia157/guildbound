using System;
using Guildbound.Core.Adventurers;
using Random = UnityEngine.Random;

namespace Guildbound.Systems.Adventurers
{
    public static class AdventurerNameGenerator
    {
        public static (string FirstName, string FamilyName) Generate(
            AdventurerNameConfig config,
            AdventurerGender gender)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            string[] firstNames = gender switch
            {
                AdventurerGender.Male => config.MaleNames,
                AdventurerGender.Female => config.FemaleNames,
                _ => throw new ArgumentOutOfRangeException(nameof(gender))
            };

            string firstName = PickRandom(firstNames);
            string familyName = PickRandom(config.FamilyNames);

            return (firstName, familyName);
        }

        private static string PickRandom(string[] names)
        {
            if (names == null || names.Length == 0)
            {
                throw new InvalidOperationException(
                    "Name list is empty.");
            }

            int index = Random.Range(0, names.Length);

            return names[index];
        }
    }
}