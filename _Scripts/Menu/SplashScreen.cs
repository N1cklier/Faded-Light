using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    [Header("Настройки")]
    public Image blackScreen;
    public Image companyLogo;
    public float initialBlackDuration = 1f;
    public float logoDisplayDuration = 3f;
    public float fadeDuration = 0.5f;

    [Header("Звук")]
    public AudioClip logoAppearSound;
    public float soundVolume = 0.8f;

    private void Start()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = Color.black;
        }

        StartCoroutine(SplashSequence());
    }

    private IEnumerator SplashSequence()
    {
        yield return null;

        if (MusicPlayer.Instance != null)
        {
            MusicPlayer.Instance.StopMusicWithFade(0f);
        }

        if (blackScreen != null)
        {
            blackScreen.color = Color.black;
            blackScreen.gameObject.SetActive(true);
        }

        if (companyLogo != null)
        {
            companyLogo.color = new Color(1, 1, 1, 0);
            companyLogo.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(initialBlackDuration);

        if (logoAppearSound != null)
        {
            if (SoundPlayer.Instance != null)
                SoundPlayer.Instance.Play(logoAppearSound, soundVolume);
            else
                AudioSource.PlayClipAtPoint(logoAppearSound, Camera.main.transform.position, soundVolume);
        }

        if (companyLogo != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
                companyLogo.color = new Color(1, 1, 1, alpha);
                yield return null;
            }
            companyLogo.color = new Color(1, 1, 1, 1);
        }

        yield return new WaitForSeconds(logoDisplayDuration);

        if (companyLogo != null)
        {
            float timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
                companyLogo.color = new Color(1, 1, 1, alpha);
                yield return null;
            }
            companyLogo.gameObject.SetActive(false);
        }

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeToScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}