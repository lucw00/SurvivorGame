using UnityEngine;
using UnityEngine.UI;

namespace SurvivorGame.UI
{
    public class HUD : MonoBehaviour
    {
        [Header("Health Bar")]
        public Slider healthBar;
        public Text healthText;

        [Header("Experience Bar")]
        public Slider experienceBar;
        public Text levelText;

        [Header("Stats")]
        public Text timerText;
        public Text killCountText;

        private void Start()
        {
            // 订阅事件
            Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
            if (player != null)
            {
                player.OnHealthChanged.AddListener(UpdateHealthBar);
                UpdateHealthBar(player.CurrentHealth, player.MaxHealth);
            }

            Experience.ExperienceSystem expSystem = FindObjectOfType<Experience.ExperienceSystem>();
            if (expSystem != null)
            {
                expSystem.OnExperienceChanged.AddListener(UpdateExperienceBar);
                expSystem.OnLevelUp.AddListener(UpdateLevel);
            }

            Managers.GameManager gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.OnGameTimeUpdated.AddListener(UpdateTimer);
                gameManager.OnKillCountUpdated.AddListener(UpdateKillCount);
            }
        }

        private void UpdateHealthBar(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }

            if (healthText != null)
            {
                healthText.text = $"{Mathf.Ceil(current)} / {Mathf.Ceil(max)}";
            }
        }

        private void UpdateExperienceBar(int current, int required)
        {
            if (experienceBar != null)
            {
                experienceBar.maxValue = required;
                experienceBar.value = current;
            }
        }

        private void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }
        }

        private void UpdateTimer(float time)
        {
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(time / 60f);
                int seconds = Mathf.FloorToInt(time % 60f);
                timerText.text = $"{minutes:D2}:{seconds:D2}";
            }
        }

        private void UpdateKillCount(int count)
        {
            if (killCountText != null)
            {
                killCountText.text = $"击杀: {count}";
            }
        }
    }
}