using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace SurvivorGame.UI
{
    public class LevelUpPanel : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject panel;
        public Button[] upgradeButtons;
        public Text[] upgradeTexts;

        private List<Experience.UpgradeOption> currentUpgrades;

        private void Start()
        {
            Experience.ExperienceSystem expSystem = FindObjectOfType<Experience.ExperienceSystem>();
            if (expSystem != null)
            {
                expSystem.OnLevelUp.AddListener(ShowPanel);
            }

            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        private void ShowPanel(int level)
        {
            if (panel == null) return;

            currentUpgrades = Experience.ExperienceSystem.Instance.GetRandomUpgrades(3);

            for (int i = 0; i < upgradeButtons.Length && i < currentUpgrades.Count; i++)
            {
                int index = i;
                upgradeButtons[i].onClick.RemoveAllListeners();
                upgradeButtons[i].onClick.AddListener(() => SelectUpgrade(index));

                if (upgradeTexts != null && i < upgradeTexts.Length)
                {
                    upgradeTexts[i].text = currentUpgrades[i].name;
                }
            }

            panel.SetActive(true);
        }

        private void SelectUpgrade(int index)
        {
            if (currentUpgrades != null && index < currentUpgrades.Count)
            {
                currentUpgrades[index].apply?.Invoke();
            }

            ClosePanel();
        }

        private void ClosePanel()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }

            Time.timeScale = 1f;
        }
    }
}