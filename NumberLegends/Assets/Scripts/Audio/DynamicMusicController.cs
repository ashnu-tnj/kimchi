using System.Collections;
using NumberLegends.Core;
using NumberLegends.Worlds;
using UnityEngine;

namespace NumberLegends.Audio
{
    /// <summary>
    /// Layered dynamic music (PDR §18): playful exploration as the base layer,
    /// a percussion layer that fades in during combat, full orchestral boss
    /// music, and a heroic fanfare for the 67 transformation.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class DynamicMusicController : MonoBehaviour
    {
        [SerializeField] private AudioSource explorationSource;
        [SerializeField] private AudioSource percussionSource;
        [SerializeField] private AudioSource bossSource;
        [SerializeField] private AudioClip transformationFanfare; // fanfare + choir
        [SerializeField] private float fadeDuration = 1.5f;
        [SerializeField] private float combatCalmDelay = 4f;

        private float lastCombatTime;
        private bool inBossFight;

        private void OnEnable()
        {
            GameEvents.WorldStarted += HandleWorldStarted;
            GameEvents.DamageDealt += HandleDamageDealt;
            GameEvents.BossSpawned += HandleBossSpawned;
            GameEvents.BossDefeated += HandleBossDefeated;
            GameEvents.LegendaryTransformationStarted += HandleTransformation;
        }

        private void OnDisable()
        {
            GameEvents.WorldStarted -= HandleWorldStarted;
            GameEvents.DamageDealt -= HandleDamageDealt;
            GameEvents.BossSpawned -= HandleBossSpawned;
            GameEvents.BossDefeated -= HandleBossDefeated;
            GameEvents.LegendaryTransformationStarted -= HandleTransformation;
        }

        private void Update()
        {
            if (inBossFight || percussionSource == null)
                return;

            // Percussion swells while fighting, relaxes a few seconds after.
            bool inCombat = Time.time - lastCombatTime < combatCalmDelay;
            float target = inCombat ? 1f : 0f;
            percussionSource.volume = Mathf.MoveTowards(
                percussionSource.volume, target, Time.deltaTime / fadeDuration);
        }

        private void HandleWorldStarted(WorldDefinition world)
        {
            inBossFight = false;
            PlayLooped(explorationSource, world.explorationMusic, 1f);
            PlayLooped(percussionSource, world.combatPercussionLayer, 0f);
            if (bossSource != null)
                bossSource.Stop();
        }

        private void HandleDamageDealt(float _, Vector3 __, bool ___) => lastCombatTime = Time.time;

        private void HandleBossSpawned(string _)
        {
            inBossFight = true;
            var world = GameManager.Instance != null ? GameManager.Instance.CurrentWorld : null;
            StartCoroutine(CrossfadeToBoss(world != null ? world.bossMusic : null));
        }

        private void HandleBossDefeated()
        {
            inBossFight = false;
            if (bossSource != null)
                StartCoroutine(FadeOut(bossSource));
            if (explorationSource != null)
                StartCoroutine(FadeIn(explorationSource));
        }

        private void HandleTransformation()
        {
            // Music fades, then the fanfare hits (PDR §11). Uses unscaled time
            // because the game is paused during the transformation.
            if (bossSource != null && transformationFanfare != null)
            {
                bossSource.Stop();
                bossSource.PlayOneShot(transformationFanfare);
            }
        }

        private IEnumerator CrossfadeToBoss(AudioClip bossClip)
        {
            if (explorationSource != null)
                yield return FadeOut(explorationSource);
            PlayLooped(bossSource, bossClip, 1f);
        }

        private IEnumerator FadeOut(AudioSource source)
        {
            while (source.volume > 0f)
            {
                source.volume = Mathf.MoveTowards(source.volume, 0f, Time.unscaledDeltaTime / fadeDuration);
                yield return null;
            }
        }

        private IEnumerator FadeIn(AudioSource source)
        {
            if (!source.isPlaying)
                source.Play();
            while (source.volume < 1f)
            {
                source.volume = Mathf.MoveTowards(source.volume, 1f, Time.unscaledDeltaTime / fadeDuration);
                yield return null;
            }
        }

        private static void PlayLooped(AudioSource source, AudioClip clip, float volume)
        {
            if (source == null || clip == null)
                return;

            source.clip = clip;
            source.loop = true;
            source.volume = volume;
            source.Play();
        }
    }
}
