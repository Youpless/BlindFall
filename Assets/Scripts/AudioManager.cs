using UnityEngine;

namespace EmiGame
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource ambianceSource;

        [Header("Music")]
        [SerializeField] private AudioClip levelMusic;
        [SerializeField] private AudioClip victoryMusic;

        [Header("Ambiance")]
        [SerializeField] private AudioClip ambianceLoop;
        [SerializeField] private AudioClip birdsFlying;
        [SerializeField] private AudioClip treeFalling;
        [SerializeField] private AudioClip rockSlide;
        [SerializeField] private AudioClip dogBarking;
        [SerializeField] private AudioClip landingSound;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip correctSound;
        [SerializeField] private AudioClip incorrectSound;
        [SerializeField] private AudioClip errorSound;
        [SerializeField] private AudioClip gameOverSound;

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

            if (musicSource == null || sfxSource == null || ambianceSource == null)
            {
                Debug.LogError("AudioManager missing AudioSource references!");
            }
        }

        private void Start()
        {
            PlayAmbiance();
            PlayLevelMusic();
        }

        public void PlayAmbiance()
        {
            if (ambianceLoop != null && ambianceSource != null)
            {
                ambianceSource.clip = ambianceLoop;
                ambianceSource.loop = true;
                ambianceSource.volume = 0.5f;
                ambianceSource.Play();
            }
        }

        public void PlayLevelMusic()
        {
            if (levelMusic != null && musicSource != null)
            {
                musicSource.clip = levelMusic;
                musicSource.loop = true;
                musicSource.Play();
            }
        }

        public void PlayVictoryMusic()
        {
            if (victoryMusic != null && musicSource != null)
            {
                musicSource.Stop();
                musicSource.clip = victoryMusic;
                musicSource.loop = false;
                musicSource.Play();
            }
        }

        public void PlayCorrectSound()
        {
            if (correctSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(correctSound);
            }
        }

        public void PlayErrorSound()
        {
            if (incorrectSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(incorrectSound);
            }
            else if (errorSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(errorSound);
            }
        }

        public void PlayGameOverSound()
        {
            if (gameOverSound != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(gameOverSound);
            }
        }

        public void PlayDogBarking()
        {
            if (dogBarking != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(dogBarking);
            }
        }

        public void PlaySound(AudioClip clip, float volume = 1f)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }
    }
}
