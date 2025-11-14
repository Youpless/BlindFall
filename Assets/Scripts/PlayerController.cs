using UnityEngine;
using UnityEngine.InputSystem;

namespace EmiGame
{
    [RequireComponent(typeof(AudioSource))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LaneSystem laneSystem;

        [Header("Movement Settings")]
        [SerializeField] private float laneChangeDuration = 0.2f;

        private int currentLaneIndex = 1;
        private bool isChangingLane;
        private float laneChangeProgress;
        private Vector3 startPosition;
        private Vector3 targetPosition;

        private AudioSource audioSource;
        private PlayerInput playerInput;
        private InputAction moveAction;
        private float lastMoveInput;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            
            if (laneSystem == null)
            {
                laneSystem = FindFirstObjectByType<LaneSystem>();
            }

            playerInput = GetComponent<PlayerInput>();
            if (playerInput != null)
            {
                moveAction = playerInput.actions["Move"];
            }
        }

        private void Start()
        {
            transform.position = laneSystem.GetLanePosition(currentLaneIndex);
            PlayLaneSound();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            {
                return;
            }

            HandleInput();
            UpdateLaneChange();
        }

        private void HandleInput()
        {
            if (isChangingLane) return;
            if (moveAction == null) return;

            Vector2 moveInput = moveAction.ReadValue<Vector2>();
            float horizontal = moveInput.x;

            if (Mathf.Abs(horizontal) < 0.1f)
            {
                lastMoveInput = 0f;
                return;
            }

            if (lastMoveInput == 0f)
            {
                if (horizontal > 0.5f)
                {
                    ChangeLane(1);
                    lastMoveInput = 1f;
                }
                else if (horizontal < -0.5f)
                {
                    ChangeLane(-1);
                    lastMoveInput = -1f;
                }
            }
            else if (Mathf.Sign(horizontal) != Mathf.Sign(lastMoveInput))
            {
                lastMoveInput = 0f;
            }
        }

        private void ChangeLane(int direction)
        {
            int newLaneIndex = currentLaneIndex + direction;

            if (newLaneIndex < 0 || newLaneIndex >= laneSystem.LaneCount)
            {
                return;
            }

            currentLaneIndex = newLaneIndex;
            startPosition = transform.position;
            targetPosition = laneSystem.GetLanePosition(currentLaneIndex);
            isChangingLane = true;
            laneChangeProgress = 0f;

            PlayLaneSound();
        }

        private void UpdateLaneChange()
        {
            if (!isChangingLane) return;

            laneChangeProgress += Time.deltaTime / laneChangeDuration;

            if (laneChangeProgress >= 1f)
            {
                laneChangeProgress = 1f;
                isChangingLane = false;
            }

            transform.position = Vector3.Lerp(startPosition, targetPosition, laneChangeProgress);
        }

        private void PlayLaneSound()
        {
            AudioClip laneSound = laneSystem.GetLaneSound(currentLaneIndex);
            if (laneSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(laneSound);
            }
        }

        public int GetCurrentLane()
        {
            return currentLaneIndex;
        }
    }
}
