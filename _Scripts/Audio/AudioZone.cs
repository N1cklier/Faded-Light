using UnityEngine;

public class AudioZone : MonoBehaviour
{
    [Header("Настройки звука")]
    public AudioClip zoneSound;
    public float maxVolume = 1f;
    public float minVolume = 0f;
    public float maxDistance = 5f;
    public float minDistance = 0f;

    [Header("Плавность")]
    public float fadeSpeed = 2f;

    private AudioSource audioSource;
    private Transform player;
    private float currentVolume = 0f;
    private float targetVolume = 0f;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = zoneSound;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        if (AudioManager.Instance != null)
            audioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (player == null || zoneSound == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= minDistance)
            targetVolume = maxVolume;
        else if (distance >= maxDistance)
            targetVolume = minVolume;
        else
        {
            float t = (distance - minDistance) / (maxDistance - minDistance);
            targetVolume = Mathf.Lerp(maxVolume, minVolume, t);
        }

        currentVolume = Mathf.Lerp(currentVolume, targetVolume, fadeSpeed * Time.deltaTime);
        audioSource.volume = currentVolume;

        if (currentVolume > 0.01f && !audioSource.isPlaying)
            audioSource.Play();
        else if (currentVolume <= 0.01f && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, minDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxDistance);
    }
}