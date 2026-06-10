using System;
using NumberLegends.Evolution;
using NumberLegends.Worlds;
using UnityEngine;

namespace NumberLegends.Core
{
    /// <summary>
    /// Static event hub that decouples gameplay systems from UI, audio, and VFX.
    /// Gameplay code raises events; presentation layers subscribe.
    /// </summary>
    public static class GameEvents
    {
        // Run lifecycle
        public static event Action<WorldDefinition> WorldStarted;
        public static event Action<WorldDefinition> WorldCompleted;
        public static event Action PlayerDefeated;

        // Combat
        public static event Action<Vector3> EnemyDefeated;
        public static event Action<float, Vector3, bool> DamageDealt; // amount, position, isCritical
        public static event Action<string> BossSpawned;               // boss display name
        public static event Action<int> BossPhaseChanged;             // 1-based phase index
        public static event Action BossDefeated;

        // Progression
        public static event Action<int> XPCollected;          // amount
        public static event Action<int> PlayerLeveledUp;      // new level
        public static event Action<int> CoinsChanged;         // new total
        public static event Action<int> GemsChanged;          // new total

        // Evolution
        public static event Action<EvolutionStage> EvolutionUnlocked;
        public static event Action LegendaryTransformationStarted;
        public static event Action LegendaryTransformationCompleted;

        public static void RaiseWorldStarted(WorldDefinition world) => WorldStarted?.Invoke(world);
        public static void RaiseWorldCompleted(WorldDefinition world) => WorldCompleted?.Invoke(world);
        public static void RaisePlayerDefeated() => PlayerDefeated?.Invoke();

        public static void RaiseEnemyDefeated(Vector3 position) => EnemyDefeated?.Invoke(position);
        public static void RaiseDamageDealt(float amount, Vector3 position, bool isCritical) =>
            DamageDealt?.Invoke(amount, position, isCritical);
        public static void RaiseBossSpawned(string bossName) => BossSpawned?.Invoke(bossName);
        public static void RaiseBossPhaseChanged(int phase) => BossPhaseChanged?.Invoke(phase);
        public static void RaiseBossDefeated() => BossDefeated?.Invoke();

        public static void RaiseXPCollected(int amount) => XPCollected?.Invoke(amount);
        public static void RaisePlayerLeveledUp(int newLevel) => PlayerLeveledUp?.Invoke(newLevel);
        public static void RaiseCoinsChanged(int total) => CoinsChanged?.Invoke(total);
        public static void RaiseGemsChanged(int total) => GemsChanged?.Invoke(total);

        public static void RaiseEvolutionUnlocked(EvolutionStage stage) => EvolutionUnlocked?.Invoke(stage);
        public static void RaiseLegendaryTransformationStarted() => LegendaryTransformationStarted?.Invoke();
        public static void RaiseLegendaryTransformationCompleted() => LegendaryTransformationCompleted?.Invoke();
    }
}
