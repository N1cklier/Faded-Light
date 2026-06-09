using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioMixer audioMixer;
    public AudioMixerGroup musicGroup;
    public AudioMixerGroup soundsGroup;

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
    }

    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
            audioMixer.SetFloat("MusicVolume", dB);
        }
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSoundsVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
            audioMixer.SetFloat("SoundsVolume", dB);
        }
        PlayerPrefs.SetFloat("SoundsVolume", volume);
    }

    public void LoadVolumeSettings()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float soundsVol = PlayerPrefs.GetFloat("SoundsVolume", 0.75f);
        SetMusicVolume(musicVol);
        SetSoundsVolume(soundsVol);
    }
}