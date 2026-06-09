using UnityEngine;

public class OneTimeSoundTrigger : MonoBehaviour
{
    [Header("Тип звука")]
    public SoundType soundType = SoundType.Global;

    public enum SoundType
    {
        Global,
        Local
    }

    [Header("Звук")]
    public AudioClip sound;
    public float volume = 1f;

    [Header("Настройки (только для Local)")]
    public float soundRadius = 5f;
    public float fadeSpeed = 2f;

    [Header("Уникальный ID для сохранения")]
    public string triggerID;

    private AudioSource audioSource;
    private Transform player;
    private bool hasPlayed = false;
    private bool isPlaying = false;
    private float currentVolume = 0f;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (SaveManager.Instance != null && SaveManager.Instance.HasTriggered(triggerID))
        {
            hasPlayed = true;
            enabled = false;
            return;
        }

        if (soundType == SoundType.Local)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = sound;
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;

            if (AudioManager.Instance != null)
                audioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (hasPlayed) return;
        if (sound == null) return;

        if (soundType == SoundType.Global)
        {
            SoundPlayer.Instance.Play(sound, volume);
            hasPlayed = true;

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AddTriggeredSound(triggerID);
                SaveManager.Instance.Save();
            }
        }
        else if (soundType == SoundType.Local)
        {
            isPlaying = true;
            audioSource.Play();
            hasPlayed = true;

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AddTriggeredSound(triggerID);
                SaveManager.Instance.Save();
            }
        }
    }

    void Update()
    {
        if (soundType != SoundType.Local) return;
        if (player == null) return;
        if (audioSource == null) return;

        if (!hasPlayed)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            if (distance <= soundRadius)
            {
                audioSource.Play();
                hasPlayed = true;
                if (SaveManager.Instance != null)
                {
                    SaveManager.Instance.AddTriggeredSound(triggerID);
                    SaveManager.Instance.Save();
                }
            }
            return;
        }

        if (audioSource.isPlaying)
        {
            float distance = Vector2.Distance(transform.position, player.position);
            float targetVolume = 0f;

            if (distance <= soundRadius)
            {
                targetVolume = volume * (1 - distance / soundRadius);
            }

            currentVolume = Mathf.Lerp(currentVolume, targetVolume, fadeSpeed * Time.deltaTime);
            audioSource.volume = currentVolume;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (soundType == SoundType.Local && isPlaying)
        {
            isPlaying = false;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, soundRadius);
    }
}