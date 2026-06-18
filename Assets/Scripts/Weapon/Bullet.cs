using UnityEngine;

namespace SurvivorGame.Weapon
{
    public class Bullet : MonoBehaviour
    {
        [Header("Bullet Settings")]
        public float speed = 10f;
        public float lifetime = 3f;

        private Vector2 direction;
        private float damage;
        private Rigidbody2D rb;

        public void Initialize(Vector2 direction, float damage)
        {
            this.direction = direction.normalized;
            this.damage = damage;
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            Destroy(gameObject, lifetime);
        }

        private void FixedUpdate()
        {
            rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                Enemy.Enemy enemy = collision.GetComponent<Enemy.Enemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
                Destroy(gameObject);
            }
        }
    }
}