using UnityEngine;

namespace SurvivorGame.Enemy
{
    public class Enemy : MonoBehaviour
    {
        [Header("Stats")]
        public float maxHealth = 20f;
        public float moveSpeed = 2f;
        public float damage = 10f;
        public int experienceValue = 1;

        private float currentHealth;
        private Transform playerTransform;
        private Rigidbody2D rb;

        private void Awake()
        {
            currentHealth = maxHealth;
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void FixedUpdate()
        {
            if (playerTransform == null) return;

            Vector2 direction = (playerTransform.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        }

        public void TakeDamage(float damage)
        {
            currentHealth -= damage;

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            Managers.GameManager.Instance.AddKill();

            // 掉落经验宝石
            Experience.ExperienceGem.SpawnGem(transform.position, experienceValue);

            Destroy(gameObject);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                Player.PlayerController player = collision.gameObject.GetComponent<Player.PlayerController>();
                if (player != null)
                {
                    player.TakeDamage(damage * Time.deltaTime);
                }
            }
        }
    }
}