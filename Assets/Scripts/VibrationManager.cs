using UnityEngine;
using UnityEngine.InputSystem;

namespace EmiGame
{
    public class VibrationManager : MonoBehaviour
    {
        public static VibrationManager Instance { get; private set; }

        [Header("Vibration Settings")]
        [SerializeField] private float vibrationDuration = 0.1f;
        [SerializeField] private bool enableVibration = true;

        private Gamepad currentGamepad;
        private float lastVibrationTime;
        private const float VIBRATION_COOLDOWN = 0.15f;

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

        private void Update()
        {
            currentGamepad = Gamepad.current;
        }

        public void TriggerVibration(float intensity, int lane)
        {
            if (!enableVibration) return;
            if (currentGamepad == null) return;
            if (Time.time - lastVibrationTime < VIBRATION_COOLDOWN) return;

            float lowFreq = intensity * GetLaneVibrationPattern(lane, true);
            float highFreq = intensity * GetLaneVibrationPattern(lane, false);

            currentGamepad.SetMotorSpeeds(lowFreq, highFreq);
            
            lastVibrationTime = Time.time;
            Invoke(nameof(StopVibration), vibrationDuration);
        }

        private float GetLaneVibrationPattern(int lane, bool lowFrequency)
        {
            return lane switch
            {
                0 => lowFrequency ? 0.3f : 0.7f,
                1 => lowFrequency ? 0.6f : 0.6f,
                2 => lowFrequency ? 0.7f : 0.3f,
                _ => 0.5f
            };
        }

        private void StopVibration()
        {
            if (currentGamepad != null)
            {
                currentGamepad.SetMotorSpeeds(0f, 0f);
            }
        }

        private void OnDestroy()
        {
            StopVibration();
        }

        public void SetVibrationEnabled(bool enabled)
        {
            enableVibration = enabled;
            if (!enabled)
            {
                StopVibration();
            }
        }
    }
}
