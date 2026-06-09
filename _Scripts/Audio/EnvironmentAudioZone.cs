using UnityEngine;

public class EnvironmentAudioZone : MonoBehaviour
{
    [Header("Настройки звука")]
    public AudioClip environmentSound; 
    [Range(0f, 1f)] public float volume = 0.3f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = environmentSound;
        audioSource.loop = true; 
        audioSource.volume = volume;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        if (AudioManager.Instance != null)
            audioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audioSource.Play();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            audioSource.Stop();
        }
    }
}