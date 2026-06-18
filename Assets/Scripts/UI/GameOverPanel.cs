using UnityEngine;
using UnityEngine.UI;

namespace SurvivorGame.UI
{
    public class GameOverPanel : MonoBehaviour
    {
        [Header("UI References")]
        public GameObject panel;
        public Text survivalTimeText;
        public Text killCountText;
        public Button restartButton;

        private void Start()
        {
            Managers.GameManager gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                gameManager.OnGameOver.AddListener(ShowPanel);
            }

            if (panel != null)
            {
                panel.SetActive(false);
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartGame);
            }
        }

        private void ShowPanel()
        {
            if (panel == null) return;

            Managers.GameManager gameManager = Managers.GameManager.Instance;
            if (gameManager != null)
            {
                if (survivalTimeText != null)
                {
                    int minutes = Mathf.FloorToInt(gameManager.GameTime / 60f);
                    int seconds = Mathf.FloorToInt(gameManager.GameTime % 60f);
                    survivalTimeText.text = $"存活时间: {minutes:D2}:{seconds:D2}";
                }

                if (killCountText != null)
                {
                    killCountText.text = $"击杀数: {gameManager.KillCount}";
                }
            }

            panel.SetActive(true);
        }

        private void RestartGame()
        {
            Managers.GameManager.Instance.RestartGame();
        }
    }
}