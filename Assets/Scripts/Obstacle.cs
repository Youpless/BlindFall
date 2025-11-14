using UnityEngine;

namespace EmiGame
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class Obstacle : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private int targetLane;
        [SerializeField] private float vibrationDistance = 3f;

        [Header("Audio")]
        [SerializeField] private AudioClip hitSound;
        [SerializeField] private string[] hitMessages = new string[]
        {
            "Aïe, j'ai trébuché sur une pierre !",
            "Ouch, un obstacle !",
            "Je dois faire plus attention...",
            "Ça fait mal..."
        };

        private bool hasHit;
        private Transform playerTransform;
        private BoxCollider2D boxCollider;

        private void Awake()
        {
            boxCollider = GetComponent<BoxCollider2D>();
            boxCollider.isTrigger = true;
        }

        private void Start()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            transform.position += Vector3.down * moveSpeed * Time.deltaTime;

            if (transform.position.y < -10f)
            {
                Destroy(gameObject);
            }

            CheckVibration();
        }

        private void CheckVibration()
        {
            if (playerTransform == null || hasHit) return;

            float distance = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distance <= vibrationDistance)
            {
                PlayerController playerController = playerTransform.GetComponent<PlayerController>();
                if (playerController != null && playerController.GetCurrentLane() == targetLane)
                {
                    float intensity = 1f - (distance / vibrationDistance);
                    VibrationManager.Instance?.TriggerVibration(intensity, targetLane);
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasHit) return;

            if (other.CompareTag("Player"))
            {
                PlayerController playerController = other.GetComponent<PlayerController>();
                if (playerController != null && playerController.GetCurrentLane() == targetLane)
                {
                    HitPlayer();
                }
            }
        }

        private void HitPlayer()
        {
            hasHit = true;

            GameManager.Instance?.LoseLife();
            AudioManager.Instance?.PlayErrorSound();

            if (hitSound != null && Camera.main != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, Camera.main.transform.position);
            }

            string randomMessage = hitMessages[Random.Range(0, hitMessages.Length)];
            UIManager.Instance?.ShowMessage(randomMessage);

            Destroy(gameObject);
        }

        public void SetTargetLane(int lane)
        {
            targetLane = lane;
        }
    }
}
