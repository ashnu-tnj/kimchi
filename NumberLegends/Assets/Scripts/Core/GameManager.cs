using NumberLegends.Worlds;
using UnityEngine;

namespace NumberLegends.Core
{
    public enum GameState
    {
        OpeningCinematic,
        Playing,
        UpgradeChoice,
        LegendaryTransformation,
        BossBattle,
        Victory,
        Defeat
    }

    /// <summary>
    /// Top-level game state machine. Persists across scenes and owns the
    /// pause/resume rules for each state (upgrade choice and the legendary
    /// transformation freeze gameplay time).
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private WorldDefinition[] worlds;
        [SerializeField] private bool skipCinematicInEditor;

        public GameState State { get; private set; } = GameState.OpeningCinematic;
        public WorldDefinition CurrentWorld { get; private set; }
        public int CurrentWorldIndex { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            // PDR §22: 60 FPS on mid-range Android, battery efficient.
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        private void OnEnable()
        {
            GameEvents.PlayerDefeated += HandlePlayerDefeated;
            GameEvents.BossDefeated += HandleBossDefeated;
            GameEvents.LegendaryTransformationCompleted += HandleTransformationCompleted;
        }

        private void OnDisable()
        {
            GameEvents.PlayerDefeated -= HandlePlayerDefeated;
            GameEvents.BossDefeated -= HandleBossDefeated;
            GameEvents.LegendaryTransformationCompleted -= HandleTransformationCompleted;
        }

        private void Start()
        {
            if (Application.isEditor && skipCinematicInEditor)
                StartWorld(SaveSystem.Data.highestWorldUnlocked);
            else
                SetState(GameState.OpeningCinematic);
        }

        public void StartWorld(int worldIndex)
        {
            CurrentWorldIndex = Mathf.Clamp(worldIndex, 0, worlds.Length - 1);
            CurrentWorld = worlds[CurrentWorldIndex];
            SetState(GameState.Playing);
            GameEvents.RaiseWorldStarted(CurrentWorld);
        }

        public void EnterBossBattle() => SetState(GameState.BossBattle);

        public void EnterUpgradeChoice() => SetState(GameState.UpgradeChoice);

        public void ResumePlaying() => SetState(State == GameState.BossBattle ? GameState.BossBattle : GameState.Playing);

        public void BeginLegendaryTransformation() => SetState(GameState.LegendaryTransformation);

        public void SetState(GameState newState)
        {
            State = newState;

            // Upgrade choice and the transformation cinematic freeze the action;
            // TimeSlowAbility manages its own partial slow-down while Playing.
            Time.timeScale = newState is GameState.UpgradeChoice or GameState.LegendaryTransformation ? 0f : 1f;
        }

        private void HandlePlayerDefeated()
        {
            SetState(GameState.Defeat);
            SaveSystem.Save();
        }

        private void HandleBossDefeated()
        {
            GameEvents.RaiseWorldCompleted(CurrentWorld);

            bool finalWorld = CurrentWorldIndex >= worlds.Length - 1;
            if (finalWorld)
            {
                // Dark Zero is down — the kingdom is restored (PDR §21).
                SetState(GameState.Victory);
            }
            else
            {
                SaveSystem.Data.highestWorldUnlocked =
                    Mathf.Max(SaveSystem.Data.highestWorldUnlocked, CurrentWorldIndex + 1);
                SetState(GameState.Playing);
            }

            SaveSystem.Save();
        }

        private void HandleTransformationCompleted() => ResumePlaying();
    }
}
