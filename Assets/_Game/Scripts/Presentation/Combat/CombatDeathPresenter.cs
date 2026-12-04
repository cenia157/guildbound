using UnityEngine;

namespace Guildbound.Presentation.Combat
{
    public class CombatDeathPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField]
        private GameObject visual;

        [SerializeField]
        private GameObject shadow;

        private ICombatant combatant;

        private bool isDeathPresented;

        private void Awake()
        {
            combatant = GetComponent<ICombatant>();

            if (combatant == null)
            {
                Debug.LogError(
                    "ICombatant component is missing.",
                    this);

                enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (isDeathPresented)
                return;

            if (!combatant.IsInitialized)
                return;

            if (!combatant.IsDead)
                return;

            PresentDeath();
        }

        private void PresentDeath()
        {
            isDeathPresented = true;

            if (visual != null)
                visual.SetActive(false);

            if (shadow != null)
                shadow.SetActive(false);

            Debug.Log(
                $"[Death Presented] {combatant.Name}");
        }
    }
}