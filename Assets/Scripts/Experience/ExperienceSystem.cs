using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace SurvivorGame.Experience
{
    public class ExperienceSystem : MonoBehaviour
    {
        public static ExperienceSystem Instance { get; private set; }

        [Header("Experience Settings")]
        public int currentLevel = 1;
        public int currentExperience = 0;

        public UnityEvent<int, int> OnExperienceChanged;
        public UnityEvent<int> OnLevelUp;

        private int ExperienceToNextLevel => currentLevel * 10;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddExperience(int amount)
        {
            currentExperience += amount;
            OnExperienceChanged?.Invoke(currentExperience, ExperienceToNextLevel);

            while (currentExperience >= ExperienceToNextLevel)
            {
                LevelUp();
            }
        }

        private void LevelUp()
        {
            currentExperience -= ExperienceToNextLevel;
            currentLevel++;
            OnExperienceChanged?.Invoke(currentExperience, currentLevel * 10);
            OnLevelUp?.Invoke(currentLevel);

            // 暂停游戏显示升级面板
            Time.timeScale = 0f;
        }

        public List<UpgradeOption> GetRandomUpgrades(int count = 3)
        {
            List<UpgradeOption> allUpgrades = new List<UpgradeOption>
            {
                new UpgradeOption("攻击力 +5", () => {
                    Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
                    if (player != null) player.IncreaseAttackPower(5f);
                }),
                new UpgradeOption("攻击速度 +0.2秒", () => {
                    Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
                    if (player != null) player.DecreaseAttackInterval(0.2f);
                }),
                new UpgradeOption("移动速度 +0.5", () => {
                    Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
                    if (player != null) player.IncreaseMoveSpeed(0.5f);
                }),
                new UpgradeOption("最大生命值 +20", () => {
                    Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
                    if (player != null) player.IncreaseMaxHealth(20f);
                }),
                new UpgradeOption("恢复 30% 生命值", () => {
                    Player.PlayerController player = FindObjectOfType<Player.PlayerController>();
                    if (player != null) player.Heal(player.MaxHealth * 0.3f);
                })
            };

            // 随机选择指定数量的升级选项
            List<UpgradeOption> selectedUpgrades = new List<UpgradeOption>();
            List<UpgradeOption> availableUpgrades = new List<UpgradeOption>(allUpgrades);

            for (int i = 0; i < Mathf.Min(count, availableUpgrades.Count); i++)
            {
                int index = Random.Range(0, availableUpgrades.Count);
                selectedUpgrades.Add(availableUpgrades[index]);
                availableUpgrades.RemoveAt(index);
            }

            return selectedUpgrades;
        }
    }

    public class UpgradeOption
    {
        public string name;
        public System.Action apply;

        public UpgradeOption(string name, System.Action apply)
        {
            this.name = name;
            this.apply = apply;
        }
    }
}