namespace Guildbound.Core.Combat
{
    public readonly struct CombatDamageResult
    {
        public float Damage { get; }
        public bool IsEvaded { get; }
        public bool IsCritical { get; }

        public CombatDamageResult(
            float damage,
            bool isEvaded,
            bool isCritical)
        {
            Damage = damage;
            IsEvaded = isEvaded;
            IsCritical = isCritical;
        }
    }
}