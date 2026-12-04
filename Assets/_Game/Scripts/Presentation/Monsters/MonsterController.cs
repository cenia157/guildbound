using System;
using UnityEngine;
using Guildbound.Core.Monsters;
using Guildbound.Core.Combat;
using Guildbound.Presentation.Combat;

namespace Guildbound.Presentation.Monsters
{
    public class MonsterController : MonoBehaviour, ICombatant
    {
        [SerializeField]
        private MonsterData data;

        public MonsterData Data => data;

        public bool IsInitialized { get; private set; }

        // ICombatant
        public string Id => data.Id;

        public string Name => data.Name;

        public CombatTeam Team => CombatTeam.Monster;

        public CombatStats Stats => data.Stats;

        public CombatState CombatState => data.CombatState;

        public Transform Transform => transform;

        public bool IsDead => data.CombatState.IsDead;

        public void Initialize(MonsterData monsterData)
        {
            if (IsInitialized)
                throw new InvalidOperationException(
                    "Monster is already initialized.");

            if (monsterData == null)
                throw new ArgumentNullException(
                    nameof(monsterData));

            data = monsterData;

            gameObject.name = data.Name;

            IsInitialized = true;
        }
    }
}