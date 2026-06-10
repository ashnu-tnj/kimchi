using NumberLegends.Core;
using NumberLegends.Player;
using NumberLegends.Worlds;
using UnityEngine;

namespace NumberLegends.Combat
{
    /// <summary>
    /// Spawns enemy waves around the player using the current world's enemy set,
    /// ramping intensity over time. Spawns the world boss once the wave budget
    /// is exhausted.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private float spawnRadius = 12f;
        [SerializeField] private float baseSpawnInterval = 2f;
        [SerializeField] private float minSpawnInterval = 0.4f;
        [SerializeField] private float rampDuration = 180f;
        [SerializeField] private float bossAfterSeconds = 240f;

        private WorldDefinition world;
        private float elapsed;
        private float nextSpawnTime;
        private bool bossSpawned;

        private void OnEnable() => GameEvents.WorldStarted += HandleWorldStarted;
        private void OnDisable() => GameEvents.WorldStarted -= HandleWorldStarted;

        private void HandleWorldStarted(WorldDefinition newWorld)
        {
            world = newWorld;
            elapsed = 0f;
            nextSpawnTime = 0f;
            bossSpawned = false;
        }

        private void Update()
        {
            if (world == null || bossSpawned)
                return;

            if (GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
                return;

            elapsed += Time.deltaTime;

            if (elapsed >= bossAfterSeconds)
            {
                SpawnBoss();
                return;
            }

            if (Time.time >= nextSpawnTime)
            {
                SpawnEnemy();
                float ramp = Mathf.Clamp01(elapsed / rampDuration);
                nextSpawnTime = Time.time + Mathf.Lerp(baseSpawnInterval, minSpawnInterval, ramp);
            }
        }

        private void SpawnEnemy()
        {
            if (world.enemyPrefabs == null || world.enemyPrefabs.Length == 0)
                return;

            var prefab = world.enemyPrefabs[Random.Range(0, world.enemyPrefabs.Length)];
            Instantiate(prefab, RandomPointAroundPlayer(), Quaternion.identity);
        }

        private void SpawnBoss()
        {
            bossSpawned = true;
            if (world.bossPrefab != null)
                Instantiate(world.bossPrefab, RandomPointAroundPlayer(), Quaternion.identity);
        }

        private Vector3 RandomPointAroundPlayer()
        {
            Vector3 center = PlayerController.Instance != null
                ? PlayerController.Instance.transform.position
                : Vector3.zero;

            // Just outside the portrait camera view so spawns feel surprising
            // but never unfair.
            Vector2 dir = Random.insideUnitCircle.normalized;
            return center + new Vector3(dir.x, 0f, dir.y) * spawnRadius;
        }
    }
}
