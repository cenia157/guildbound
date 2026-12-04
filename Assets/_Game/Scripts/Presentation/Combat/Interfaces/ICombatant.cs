using UnityEngine;
using Guildbound.Core.Combat;

namespace Guildbound.Presentation.Combat
{
    public interface ICombatant
    {
        string Id { get; }

        string Name { get; }

        CombatTeam Team { get; }

        CombatStats Stats { get; }

        CombatState CombatState { get; }

        Transform Transform { get; }

        bool IsDead { get; }

        bool IsInitialized { get; }
    }
}