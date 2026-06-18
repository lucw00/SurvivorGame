using UnityEngine;

namespace SurvivorGame.Weapon
{
    public class Weapon : MonoBehaviour
    {
        [Header("Weapon Settings")]
        public GameObject bulletPrefab;
        public Transform firePoint;

        private Player.PlayerController player;
        private float attackTimer;

        private void Start()
        {
            player = GetComponent<Player.PlayerController>();
            if (firePoint == null)
            {
                firePoint = transform;
            }
        }

        private void Update()
        {
            if (Managers.GameManager.Instance.CurrentState != Managers.GameManager.GameState.Playing)
                return;

            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0)
            {
                GameObject nearestEnemy = FindNearestEnemy();
                if (nearestEnemy != null)
                {
                    Fire(nearestEnemy.transform.position);
                    attackTimer = player.attackInterval;
                }
            }
        }

        private GameObject FindNearestEnemy()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            GameObject nearest = null;
            float nearestDistance = Mathf.Infinity;

            foreach (GameObject enemy in enemies)
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        private void Fire(Vector3 targetPosition)
        {
            if (bulletPrefab == null) return;

            Vector2 direction = (targetPosition - firePoint.position).normalized;

            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Bullet bulletScript = bullet.GetComponent<Bullet>();

            if (bulletScript != null)
            {
                bulletScript.Initialize(direction, player.attackPower);
            }
        }
    }
}