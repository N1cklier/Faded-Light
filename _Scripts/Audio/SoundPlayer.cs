using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    public static SoundPlayer Instance;

    private AudioSource audioSource;

    [Header("UI Sounds")]
    public AudioClip uiClickSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (AudioManager.Instance != null)
            audioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;
    }

    public void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip, volume);
    }

    public void PlayUIClick()
    {
        if (uiClickSound != null)
            audioSource.PlayOneShot(uiClickSound);
    }

    public void PlayInterrupt(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.Play();
    }
}