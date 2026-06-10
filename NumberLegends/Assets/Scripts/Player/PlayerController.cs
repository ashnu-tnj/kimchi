using NumberLegends.Combat;
using NumberLegends.Core;
using NumberLegends.Input;
using UnityEngine;

namespace NumberLegends.Player
{
    /// <summary>
    /// Moves the hero from drag input and forwards damage/defeat to the rest of
    /// the game. Movement happens on the XZ plane (portrait top-down view).
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(Damageable))]
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        [SerializeField] private DragInputController input;
        [SerializeField] private Transform visualRoot;
        [SerializeField] private float turnSpeed = 720f;

        public PlayerStats Stats { get; private set; }
        public Damageable Health { get; private set; }
        public bool IsMoving { get; private set; }

        /// <summary>Set by ShieldCharge/UltimateShield to ignore incoming damage.</summary>
        public bool Invulnerable { get; set; }

        private void Awake()
        {
            Instance = this;
            Stats = GetComponent<PlayerStats>();
            Health = GetComponent<Damageable>();
        }

        private void OnEnable()
        {
            Health.Died += HandleDeath;
            Health.DamageRequested += FilterIncomingDamage;
        }

        private void OnDisable()
        {
            Health.Died -= HandleDeath;
            Health.DamageRequested -= FilterIncomingDamage;
        }

        private void Start() => Health.SetMaxHealth(Stats.MaxHealth, refill: true);

        private void Update()
        {
            Vector2 move = input != null ? input.MoveInput : Vector2.zero;
            IsMoving = move.sqrMagnitude > 0.001f;
            if (!IsMoving)
                return;

            var direction = new Vector3(move.x, 0f, move.y);
            transform.position += direction * (Stats.MoveSpeed * Time.deltaTime);

            if (visualRoot != null)
            {
                Quaternion target = Quaternion.LookRotation(direction.normalized, Vector3.up);
                visualRoot.rotation = Quaternion.RotateTowards(visualRoot.rotation, target, turnSpeed * Time.deltaTime);
            }
        }

        private void FilterIncomingDamage(ref float amount)
        {
            if (Invulnerable)
                amount = 0f;
        }

        private void HandleDeath() => GameEvents.RaisePlayerDefeated();
    }
}
