using NumberLegends.Player;
using UnityEngine;

namespace NumberLegends.Progression
{
    /// <summary>
    /// XP pickup dropped by enemies. Flies to the hero with a satisfying magnet
    /// pull once inside the magnet radius (PDR §16: glow burst + particle pickup).
    /// </summary>
    public class XPGem : MonoBehaviour
    {
        [SerializeField] private float magnetSpeed = 10f;
        [SerializeField] private float collectDistance = 0.5f;
        [SerializeField] private GameObject pickupVfxPrefab;

        private int xpValue;
        private bool magnetized;

        public void Initialize(int value) => xpValue = value;

        private void Update()
        {
            var player = PlayerController.Instance;
            if (player == null)
                return;

            Vector3 toPlayer = player.transform.position - transform.position;
            float distance = toPlayer.magnitude;

            if (!magnetized && distance <= player.Stats.XPMagnetRadius)
                magnetized = true;

            if (magnetized)
            {
                // Accelerating pull feels juicier than constant speed.
                transform.position += toPlayer.normalized * (magnetSpeed * Time.deltaTime);

                if (distance <= collectDistance)
                    Collect(player);
            }
        }

        private void Collect(PlayerController player)
        {
            int amount = Mathf.RoundToInt(xpValue * player.Stats.XPGain);
            Core.GameEvents.RaiseXPCollected(amount);

            if (pickupVfxPrefab != null)
                Instantiate(pickupVfxPrefab, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }
    }
}
