using UnityEngine;
using System.Collections;

public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance;

    [Header("Музыка")]
    public AudioClip mainMenuMusic;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;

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
            audioSource.outputAudioMixerGroup = AudioManager.Instance.musicGroup;

        audioSource.loop = true;
    }

    void Start()
    {
        PlayMainMenuMusic();
    }

    public void ResetVolume()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        audioSource.volume = 0.3f;
    }

    public void PlayMainMenuMusic()
    {
        if (mainMenuMusic != null)
        {
            ResetVolume();
            PlayMusicWithFade(mainMenuMusic, 0.5f);
        }
    }

    public void PlayMusicWithFade(AudioClip newClip, float fadeDuration = 1f)
    {
        if (newClip == null) return;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        audioSource.volume = 0.3f;
        fadeCoroutine = StartCoroutine(FadeMusic(newClip, fadeDuration));
    }

    public void StopMusicWithFade(float fadeDuration = 1f)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeOutMusic(fadeDuration));
    }

    public void SwitchMusic(AudioClip newClip, float fadeDuration = 1f)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        audioSource.volume = 0.3f;

        fadeCoroutine = StartCoroutine(FadeToNewMusic(newClip, fadeDuration));
    }

    private IEnumerator FadeToNewMusic(AudioClip newClip, float fadeDuration)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / fadeDuration);
            yield return null;
        }

        audioSource.Stop();

        if (newClip != null)
        {
            audioSource.clip = newClip;
            audioSource.Play();

            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, startVolume, timer / fadeDuration);
                yield return null;
            }
        }
        else
        {
            audioSource.volume = startVolume;
        }

        fadeCoroutine = null;
    }

    private IEnumerator FadeMusic(AudioClip newClip, float fadeDuration)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;

        if (newClip != null)
        {
            audioSource.clip = newClip;
            audioSource.Play();

            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(0f, startVolume, timer / fadeDuration);
                yield return null;
            }
        }

        fadeCoroutine = null;
    }

    private IEnumerator FadeOutMusic(float fadeDuration)
    {
        float startVolume = audioSource.volume;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, timer / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
        fadeCoroutine = null;
    }
}