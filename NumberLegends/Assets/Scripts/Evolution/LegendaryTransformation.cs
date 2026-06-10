using System.Collections;
using NumberLegends.Core;
using NumberLegends.Player;
using UnityEngine;
using UnityEngine.Events;

namespace NumberLegends.Evolution
{
    /// <summary>
    /// The legendary 67 transformation (PDR §11) — a 3–5 second unskippable
    /// in-engine cinematic: the game pauses, music fades, the camera zooms, the
    /// sky darkens, energy gathers, the hero levitates, a golden explosion forms
    /// the armor and wings, and a massive beam of light fires.
    ///
    /// Visual beats (camera zoom, sky, VFX, "THE LEGEND HAS AWAKENED" VO) are
    /// wired through UnityEvents so artists can attach Cinemachine cameras,
    /// Timeline clips, and particle prefabs in the editor. Runs on unscaled time
    /// because gameplay is frozen.
    /// </summary>
    public class LegendaryTransformation : MonoBehaviour
    {
        [Header("Timing (total 3–5 seconds)")]
        [SerializeField] private float gatherDuration = 1.5f;
        [SerializeField] private float levitateHeight = 1.5f;
        [SerializeField] private float explosionDuration = 1f;
        [SerializeField] private float beamDuration = 1.5f;

        [Header("Sequence hooks")]
        public UnityEvent onSequenceStarted;   // music fade + camera zoom + sky darkens
        public UnityEvent onEnergyGathering;
        public UnityEvent onGoldenExplosion;   // armor forms, wings emerge
        public UnityEvent onLegendaryBeam;     // massive beam of light + "THE LEGEND HAS AWAKENED."
        public UnityEvent onSequenceCompleted;

        public void Play(PlayerController player) => StartCoroutine(Run(player));

        private IEnumerator Run(PlayerController player)
        {
            GameManager.Instance?.BeginLegendaryTransformation();
            GameEvents.RaiseLegendaryTransformationStarted();
            onSequenceStarted?.Invoke();

            // Energy gathers while the hero levitates.
            onEnergyGathering?.Invoke();
            Transform hero = player.transform;
            Vector3 groundPosition = hero.position;
            Vector3 airPosition = groundPosition + Vector3.up * levitateHeight;

            for (float t = 0f; t < gatherDuration; t += Time.unscaledDeltaTime)
            {
                hero.position = Vector3.Lerp(groundPosition, airPosition, t / gatherDuration);
                yield return null;
            }

            onGoldenExplosion?.Invoke();
            yield return new WaitForSecondsRealtime(explosionDuration);

            onLegendaryBeam?.Invoke();
            yield return new WaitForSecondsRealtime(beamDuration);

            hero.position = groundPosition;
            onSequenceCompleted?.Invoke();
            GameEvents.RaiseLegendaryTransformationCompleted();
        }
    }
}
