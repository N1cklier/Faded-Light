using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance;

    public Image fadeImage;
    public float fadeDuration = 0.5f;
    [Header("Звуки")]
    public AudioClip doorOpenSound;

    private bool isLoading = false;
    public System.Action OnBeforeSceneLoad;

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

        if (fadeImage == null)
            fadeImage = GetComponent<Image>();

        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            fadeImage.color = new Color(0, 0, 0, 0);
        }
    }

    public void FadeToScene(string sceneName)
    {
        if (!gameObject.activeInHierarchy)
        {
            gameObject.SetActive(true);
        }

        if (isLoading) return;
        isLoading = true;
        StartCoroutine(FadeToSceneRoutine(sceneName));
    }

    private IEnumerator FadeToSceneRoutine(string sceneName)
    {
        fadeImage.gameObject.SetActive(true);

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeDuration;
            Color c = fadeImage.color;
            c.a = Mathf.Lerp(0, 1, t);
            fadeImage.color = c;
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 1);

        OnBeforeSceneLoad?.Invoke();

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StartCoroutine(FinishFade(scene.name));
    }

    private IEnumerator FinishFade(string sceneName)
    {
        yield return null;
        yield return null;

        if (SaveManager.Instance != null && sceneName != "MainMenu")
        {
            SaveManager.Instance.ApplySave();
        }

        if (sceneName == "MainMenu" && VolumeController.Instance != null)
        {
            VolumeController.Instance.ResetToDefault();
            yield return null;
        }

        yield return null;
        yield return null;

        if (doorOpenSound != null && SoundPlayer.Instance != null && sceneName != "MainMenu")
        {
            SoundPlayer.Instance.Play(doorOpenSound);
            yield return new WaitForSeconds(0.2f);
        }

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float t = timer / fadeDuration;
            Color c = fadeImage.color;
            c.a = Mathf.Lerp(1, 0, t);
            fadeImage.color = c;
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 0);
        isLoading = false;
    }

    public IEnumerator FadeOut(float duration)
    {
        if (fadeImage == null) yield break;

        fadeImage.gameObject.SetActive(true);
        float timer = 0f;
        Color color = fadeImage.color;
        color.a = 0;
        fadeImage.color = color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            color.a = Mathf.Lerp(0, 1, t);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1;
        fadeImage.color = color;
    }

    public IEnumerator FadeIn(float duration)
    {
        if (fadeImage == null) yield break;

        fadeImage.gameObject.SetActive(true);
        float timer = 0f;
        Color color = fadeImage.color;
        color.a = 1;
        fadeImage.color = color;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            color.a = Mathf.Lerp(1, 0, t);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0;
        fadeImage.color = color;
    }

    public bool IsTransitioning()
    {
        return isLoading;
    }
}