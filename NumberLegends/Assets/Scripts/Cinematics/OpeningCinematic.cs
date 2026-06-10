using System;
using System.Collections;
using NumberLegends.Core;
using UnityEngine;
using UnityEngine.Events;

namespace NumberLegends.Cinematics
{
    /// <summary>
    /// Sequences the six-scene opening cinematic (PDR §6), 20–30 seconds total:
    /// Peaceful Kingdom → The Guardian → The Darkness → The Fall →
    /// A New Beginning → Gameplay Start ("BECOME THE NEXT 67").
    ///
    /// Each scene's visuals (Timeline clips, Cinemachine shots, narrator VO)
    /// attach via UnityEvents in the editor. The cinematic is tap-to-skip after
    /// the first viewing so returning players reach gameplay fast.
    /// </summary>
    public class OpeningCinematic : MonoBehaviour
    {
        [Serializable]
        public class Scene
        {
            public string narratorLine;
            public float duration = 4f;
            public UnityEvent onEnter;
        }

        [Tooltip("Six scenes in PDR order.")]
        [SerializeField] private Scene[] scenes;
        [SerializeField] private UnityEvent onObjectiveRevealed; // "BECOME THE NEXT 67"
        [SerializeField] private bool allowSkipAfterFirstViewing = true;

        private const string SeenKey = "OpeningCinematicSeen";

        public event Action<string> NarratorLineChanged;

        private bool skipRequested;

        private void Start() => StartCoroutine(Play());

        private void Update()
        {
            bool canSkip = allowSkipAfterFirstViewing && PlayerPrefs.GetInt(SeenKey, 0) == 1;
            if (canSkip && (UnityEngine.Input.touchCount > 0 || UnityEngine.Input.GetMouseButtonDown(0)))
                skipRequested = true;
        }

        private IEnumerator Play()
        {
            foreach (var scene in scenes)
            {
                if (skipRequested)
                    break;

                scene.onEnter?.Invoke();
                NarratorLineChanged?.Invoke(scene.narratorLine);

                for (float t = 0f; t < scene.duration && !skipRequested; t += Time.deltaTime)
                    yield return null;
            }

            PlayerPrefs.SetInt(SeenKey, 1);
            onObjectiveRevealed?.Invoke();
            GameManager.Instance?.StartWorld(SaveSystem.Data.highestWorldUnlocked);
        }
    }
}
