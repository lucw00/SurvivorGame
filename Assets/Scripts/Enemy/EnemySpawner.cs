using UnityEngine;

namespace SurvivorGame.Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        public GameObject enemyPrefab;
        public float initialSpawnInterval = 2f;
        public float minSpawnInterval = 0.5f;
        public float intervalDecreaseRate = 0.1f;
        public float spawnDistance = 15f;

        private float currentSpawnInterval;
        private float spawnTimer;
        private Transform playerTransform;

        private void Start()
        {
            currentSpawnInterval = initialSpawnInterval;
            spawnTimer = currentSpawnInterval;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (Managers.GameManager.Instance.CurrentState != Managers.GameManager.GameState.Playing)
                return;

            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0)
            {
                SpawnEnemy();
                spawnTimer = currentSpawnInterval;

                // 随时间加快生成速度
                currentSpawnInterval = Mathf.Max(
                    minSpawnInterval,
                    currentSpawnInterval - intervalDecreaseRate / 60f * Time.deltaTime
                );
            }
        }

        private void SpawnEnemy()
        {
            if (playerTransform == null || enemyPrefab == null) return;

            // 在玩家周围随机位置生成敌人
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 spawnOffset = new Vector2(
                Mathf.Cos(angle) * spawnDistance,
                Mathf.Sin(angle) * spawnDistance
            );

            Vector3 spawnPosition = (Vector2)playerTransform.position + spawnOffset;

            Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        }
    }
}