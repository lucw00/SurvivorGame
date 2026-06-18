using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public enum GameState
        {
            Playing,
            Paused,
            GameOver
        }

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public float GameTime { get; private set; } = 0f;
        public int KillCount { get; private set; } = 0;

        public UnityEvent OnGameOver;
        public UnityEvent<float> OnGameTimeUpdated;
        public UnityEvent<int> OnKillCountUpdated;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                GameTime += Time.deltaTime;
                OnGameTimeUpdated?.Invoke(GameTime);
            }
        }

        public void AddKill()
        {
            KillCount++;
            OnKillCountUpdated?.Invoke(KillCount);
        }

        public void TriggerGameOver()
        {
            CurrentState = GameState.GameOver;
            Time.timeScale = 0f;
            OnGameOver?.Invoke();
        }

        public void RestartGame()
        {
            GameTime = 0f;
            KillCount = 0;
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }
}