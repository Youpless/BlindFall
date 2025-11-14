using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace EmiGame
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject levelCompletePanel;

        [Header("Message Settings")]
        [SerializeField] private float messageDuration = 2f;

        private float messageTimer;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);

            if (messageText != null)
                messageText.text = "";

            UpdateLivesDisplay(GameManager.Instance?.CurrentLives ?? 3);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnLivesChanged.AddListener(UpdateLivesDisplay);
                GameManager.Instance.OnGameOver.AddListener(ShowGameOver);
                GameManager.Instance.OnLevelComplete.AddListener(ShowLevelComplete);
            }
        }

        private void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f && messageText != null)
                {
                    messageText.text = "";
                }
            }
        }

        public void UpdateLivesDisplay(int lives)
        {
            if (livesText != null)
            {
                livesText.text = $"Vies: {lives}";
            }
        }

        public void ShowMessage(string message)
        {
            if (messageText != null)
            {
                messageText.text = message;
                messageTimer = messageDuration;
            }
        }

        public void ShowGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            AudioManager.Instance?.PlayGameOverSound();
        }

        public void ShowLevelComplete()
        {
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
            }

            AudioManager.Instance?.PlayVictoryMusic();
        }

        public void OnRestartButton()
        {
            GameManager.Instance?.RestartLevel();
        }
    }
}
