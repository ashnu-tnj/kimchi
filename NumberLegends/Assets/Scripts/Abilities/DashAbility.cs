using UnityEngine;

namespace NumberLegends.Abilities
{
    /// <summary>Number 1 — Explorer: a quick burst of speed away from danger.</summary>
    public class DashAbility : Ability
    {
        [SerializeField] private float dashDistance = 3f;
        [SerializeField] private float dangerRadius = 1.5f;
        [SerializeField] private GameObject dashVfxPrefab;

        protected override bool ShouldActivate() =>
            Player.IsMoving && CountEnemiesWithin(dangerRadius) > 0;

        protected override void Activate()
        {
            // Dash forward along the current facing/movement direction.
            Vector3 forward = Player.transform.forward;
            Player.transform.position += new Vector3(forward.x, 0f, forward.z).normalized * dashDistance;

            if (dashVfxPrefab != null)
                Instantiate(dashVfxPrefab, Player.transform.position, Quaternion.identity);
        }
    }
}
