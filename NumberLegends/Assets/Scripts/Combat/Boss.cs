using NumberLegends.Core;
using UnityEngine;
using UnityEngine.Events;

namespace NumberLegends.Combat
{
    /// <summary>
    /// Three-phase boss framework (PDR §14). Phases switch at health thresholds:
    /// phase 1 = basic attacks, phase 2 = new abilities, phase 3 = desperation
    /// mode. Per-boss behavior is wired through UnityEvents so each boss prefab
    /// (Stone Beetle, King Cupcake, Crystal Titan, Storm Dragon, Dark Zero)
    /// composes its own attack patterns without subclassing.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    public class Boss : MonoBehaviour
    {
        [SerializeField] private string displayName = "Stone Beetle";
        [SerializeField, Range(0f, 1f)] private float phase2Threshold = 0.66f;
        [SerializeField, Range(0f, 1f)] private float phase3Threshold = 0.33f;

        [Header("Phase hooks")]
        public UnityEvent onIntro;            // camera zoom + name reveal + music
        public UnityEvent onPhase2;
        public UnityEvent onPhase3Desperation;
        public UnityEvent onDefeated;

        public int CurrentPhase { get; private set; } = 1;
        public Damageable Health { get; private set; }

        private void Awake() => Health = GetComponent<Damageable>();

        private void OnEnable()
        {
            Health.Damaged += HandleDamaged;
            Health.Died += HandleDeath;
        }

        private void OnDisable()
        {
            Health.Damaged -= HandleDamaged;
            Health.Died -= HandleDeath;
        }

        private void Start()
        {
            GameManager.Instance?.EnterBossBattle();
            GameEvents.RaiseBossSpawned(displayName);
            onIntro?.Invoke();
        }

        private void HandleDamaged(float _)
        {
            if (CurrentPhase < 2 && Health.HealthFraction <= phase2Threshold)
                EnterPhase(2, onPhase2);

            if (CurrentPhase < 3 && Health.HealthFraction <= phase3Threshold)
                EnterPhase(3, onPhase3Desperation);
        }

        private void EnterPhase(int phase, UnityEvent hook)
        {
            CurrentPhase = phase;
            GameEvents.RaiseBossPhaseChanged(phase);
            hook?.Invoke();
        }

        private void HandleDeath()
        {
            onDefeated?.Invoke();
            GameEvents.RaiseBossDefeated();
            Destroy(gameObject, 3f); // leave time for the defeat animation/VFX
        }
    }
}
