using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public Slider musicSlider;
    public Slider soundsSlider;
    public Button languageButton;
    public TMP_Text languageButtonText;

    void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
            if (AudioManager.Instance != null) 
                AudioManager.Instance.SetMusicVolume(musicSlider.value);
        }
        if (soundsSlider != null)
        {
            soundsSlider.value = PlayerPrefs.GetFloat("SoundsVolume", 0.75f);
            if (AudioManager.Instance != null)
                AudioManager.Instance.SetSoundsVolume(soundsSlider.value);
        }

        UpdateLanguageButton();
    }

    public void SetMusicVolume(float volume)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetMusicVolume(volume);
    }

    public void SetSoundsVolume(float volume)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSoundsVolume(volume);
    }

    public void ToggleLanguage()
    {
        if (LocalizationManager.Instance.currentLanguage == LocalizationManager.Language.Russian)
            LocalizationManager.Instance.SetLanguage(LocalizationManager.Language.English);
        else
            LocalizationManager.Instance.SetLanguage(LocalizationManager.Language.Russian);

        UpdateLanguageButton();
    }

    private void UpdateLanguageButton()
    {
        if (languageButtonText != null)
        {
            languageButtonText.text = LocalizationManager.Instance.currentLanguage == LocalizationManager.Language.Russian ? "English" : "Русский";
        }
    }
}