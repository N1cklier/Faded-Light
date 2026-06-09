using UnityEngine;
using System.Collections;

public class WhisperSound : MonoBehaviour
{
    public static WhisperSound Instance;

    public AudioClip whisperClip;
    public float targetVolume = 1f;
    public float fadeInDuration = 4f;
    public float fadeOutDuration = 4f;

    private AudioSource audioSource;
    private bool isPlaying = false;
    private Coroutine currentFade;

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
            return;
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = whisperClip;
        audioSource.loop = true;
        audioSource.volume = 0f;
        audioSource.playOnAwake = false;

        if (AudioManager.Instance != null)
            audioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;
    }

    void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.IsKeyCollected())
        {
            PlayImmediate();
        }
    }

    public void PlayWithFadeIn()
    {
        if (isPlaying) return;
        isPlaying = true;

        if (currentFade != null)
            StopCoroutine(currentFade);

        audioSource.volume = 0f;
        audioSource.Play();
        currentFade = StartCoroutine(FadeVolume(0f, targetVolume, fadeInDuration));
    }

    public void PlayImmediate()
    {
        if (isPlaying) return;
        isPlaying = true;

        if (currentFade != null)
            StopCoroutine(currentFade);

        audioSource.volume = targetVolume;
        audioSource.Play();
    }

    public void StopWithFadeOut()
    {
        if (!isPlaying) return;

        if (currentFade != null)
            StopCoroutine(currentFade);

        currentFade = StartCoroutine(FadeAndStop(targetVolume, 0f, fadeOutDuration));
    }

    public void StopImmediate()
    {
        if (!isPlaying) return;

        isPlaying = false;
        if (currentFade != null)
            StopCoroutine(currentFade);

        audioSource.Stop();
        audioSource.volume = 0f;
    }

    private IEnumerator FadeVolume(float from, float to, float duration)
    {
        float elapsed = 0f;
        audioSource.volume = from;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            audioSource.volume = Mathf.Lerp(from, to, t);
            yield return null;
        }

        audioSource.volume = to;
        currentFade = null;
    }

    private IEnumerator FadeAndStop(float from, float to, float duration)
    {
        yield return StartCoroutine(FadeVolume(from, to, duration));
        audioSource.Stop();
        audioSource.volume = 0f;
        isPlaying = false;
        currentFade = null;
    }
}