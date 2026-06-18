using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Player
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float moveSpeed = 5f;

        [Header("Stats")]
        public float maxHealth = 100f;
        public float currentHealth;
        public float attackPower = 10f;
        public float attackInterval = 1f;

        [Header("Events")]
        public UnityEvent<float, float> OnHealthChanged;
        public UnityEvent OnPlayerDeath;

        private Rigidbody2D rb;
        private Vector2 movement;
        private float lastAttackTime;

        public float CurrentHealth => currentHealth;
        public float MaxHealth => maxHealth;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            currentHealth = maxHealth;
        }

        private void Update()
        {
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");
            movement = movement.normalized;
        }

        private void FixedUpdate()
        {
            rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        }

        public void TakeDamage(float damage)
        {
            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                Die();
            }
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void IncreaseMaxHealth(float amount)
        {
            maxHealth += amount;
            currentHealth += amount;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void IncreaseMoveSpeed(float amount)
        {
            moveSpeed += amount;
        }

        public void IncreaseAttackPower(float amount)
        {
            attackPower += amount;
        }

        public void DecreaseAttackInterval(float amount)
        {
            attackInterval = Mathf.Max(0.1f, attackInterval - amount);
        }

        private void Die()
        {
            OnPlayerDeath?.Invoke();
            Managers.GameManager.Instance.TriggerGameOver();
        }
    }
}