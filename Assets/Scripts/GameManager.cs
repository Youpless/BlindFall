using UnityEngine;
using UnityEngine.Events;

namespace EmiGame
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game Settings")]
        [SerializeField] private int maxLives = 3;
        
        [Header("Events")]
        public UnityEvent<int> OnLivesChanged;
        public UnityEvent OnGameOver;
        public UnityEvent OnLevelComplete;

        private int currentLives;
        private bool isGameOver;

        public int CurrentLives => currentLives;
        public bool IsGameOver => isGameOver;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            currentLives = maxLives;
        }

        public void LoseLife()
        {
            if (isGameOver) return;

            currentLives--;
            OnLivesChanged?.Invoke(currentLives);

            if (currentLives <= 0)
            {
                GameOver();
            }
        }

        public void GameOver()
        {
            if (isGameOver) return;

            isGameOver = true;
            OnGameOver?.Invoke();
            Time.timeScale = 0f;
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }

        public void CompleteLevel()
        {
            OnLevelComplete?.Invoke();
        }
    }
}
