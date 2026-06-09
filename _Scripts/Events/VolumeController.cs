using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class VolumeController : MonoBehaviour
{
    public static VolumeController Instance;

    [Header("Volume Profile")]
    public Volume volume;
    private ColorAdjustments colorAdjustments;
    private ChannelMixer channelMixer;

    [Header("Профили для разных сцен")]
    public VolumeProfile defaultProfile;
    public VolumeProfile atticProfile;

    [Header("Default values (New Game)")]
    public float defaultWeight = 0.7f;
    public float defaultPostExposure = 0f;
    public float defaultRedRed = 50f;
    public float defaultBlueRed = -20f;
    public float defaultGreenRed = -25f;

    [Header("Guitar delivered values")]
    public float guitarWeight = 0.8f;
    public float guitarPostExposure = -0.5f;
    public float guitarRedRed = 120f;
    public float guitarBlueRed = -40f;
    public float guitarGreenRed = -30f;
    public float guitarTransitionTime = 15f;

    [Header("Key collected values")]
    public float keyWeight = 0.9f;
    public float keyPostExposure = -1f;
    public float keyRedRed = 180f;
    public float keyBlueRed = -60f;
    public float keyGreenRed = -35f;
    public float keyTransitionTime = 15f;

    private Coroutine currentTransition;
    private bool guitarApplied = false;
    private bool keyApplied = false;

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

    void Start()
    {
        InitializeVolume();
        LoadSavedState();
    }

    void InitializeVolume()
    {
        if (volume == null)
            volume = GetComponent<Volume>();

        if (volume != null && volume.profile != null)
        {
            volume.profile.TryGet(out colorAdjustments);
            volume.profile.TryGet(out channelMixer);
        }
    }

    public void ApplyGuitarEffect()
    {
        if (guitarApplied) return;
        guitarApplied = true;

        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(SmoothTransition(
            guitarWeight,
            guitarPostExposure,
            guitarRedRed,
            guitarBlueRed,
            guitarGreenRed,
            guitarTransitionTime));

        SaveState(guitarWeight, guitarPostExposure, guitarRedRed, guitarBlueRed, guitarGreenRed, guitarApplied, false);
    }

    public void ApplyKeyEffect()
    {
        if (keyApplied) return;
        keyApplied = true;

        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(SmoothTransition(
            keyWeight,
            keyPostExposure,
            keyRedRed,
            keyBlueRed,
            keyGreenRed,
            keyTransitionTime));

        SaveState(keyWeight, keyPostExposure, keyRedRed, keyBlueRed, keyGreenRed, true, keyApplied);
    }

    public void ResetToDefault()
    {
        guitarApplied = false;
        keyApplied = false;

        if (currentTransition != null)
            StopCoroutine(currentTransition);

        SetVolumeValues(defaultWeight, defaultPostExposure, defaultRedRed, defaultBlueRed, defaultGreenRed);
        SaveState(defaultWeight, defaultPostExposure, defaultRedRed, defaultBlueRed, defaultGreenRed, false, false);
    }

    private IEnumerator SmoothTransition(float targetWeight, float targetPostExposure, float targetRedRed, float targetBlueRed, float targetGreenRed, float duration)
    {
        if (volume == null)
        {
            InitializeVolume();
            if (volume == null) yield break;
        }

        float startWeight = volume.weight;
        float startPostExposure = colorAdjustments != null ? colorAdjustments.postExposure.value : 0;
        float startRedRed = channelMixer != null ? channelMixer.redOutRedIn.value : defaultRedRed;
        float startBlueRed = channelMixer != null ? channelMixer.blueOutRedIn.value : defaultBlueRed;
        float startGreenRed = channelMixer != null ? channelMixer.greenOutRedIn.value : defaultGreenRed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            volume.weight = Mathf.Lerp(startWeight, targetWeight, t);
            if (colorAdjustments != null)
                colorAdjustments.postExposure.value = Mathf.Lerp(startPostExposure, targetPostExposure, t);
            if (channelMixer != null)
            {
                channelMixer.redOutRedIn.value = Mathf.Lerp(startRedRed, targetRedRed, t);
                channelMixer.blueOutRedIn.value = Mathf.Lerp(startBlueRed, targetBlueRed, t);
                channelMixer.greenOutRedIn.value = Mathf.Lerp(startGreenRed, targetGreenRed, t);
            }

            yield return null;
        }

        SetVolumeValues(targetWeight, targetPostExposure, targetRedRed, targetBlueRed, targetGreenRed);
        currentTransition = null;
    }

    private void SetVolumeValues(float weight, float postExposure, float redRed, float blueRed, float greenRed)
    {
        if (volume != null)
            volume.weight = weight;
        if (colorAdjustments != null)
            colorAdjustments.postExposure.value = postExposure;
        if (channelMixer != null)
        {
            channelMixer.redOutRedIn.value = redRed;
            channelMixer.blueOutRedIn.value = blueRed;
            channelMixer.greenOutRedIn.value = greenRed;
        }
    }

    private void SaveState(float weight, float postExposure, float redRed, float blueRed, float greenRed, bool guitar, bool key)
    {
        PlayerPrefs.SetFloat("VolumeWeight", weight);
        PlayerPrefs.SetFloat("VolumePostExposure", postExposure);
        PlayerPrefs.SetFloat("VolumeRedRed", redRed);
        PlayerPrefs.SetFloat("VolumeBlueRed", blueRed);
        PlayerPrefs.SetFloat("VolumeGreenRed", greenRed);
        PlayerPrefs.SetInt("GuitarApplied", guitar ? 1 : 0);
        PlayerPrefs.SetInt("KeyApplied", key ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadSavedState()
    {
        if (PlayerPrefs.HasKey("VolumeWeight"))
        {
            float savedWeight = PlayerPrefs.GetFloat("VolumeWeight");
            float savedPostExposure = PlayerPrefs.GetFloat("VolumePostExposure");
            float savedRedRed = PlayerPrefs.GetFloat("VolumeRedRed");
            float savedBlueRed = PlayerPrefs.GetFloat("VolumeBlueRed");
            float savedGreenRed = PlayerPrefs.GetFloat("VolumeGreenRed");
            guitarApplied = PlayerPrefs.GetInt("GuitarApplied") == 1;
            keyApplied = PlayerPrefs.GetInt("KeyApplied") == 1;

            SetVolumeValues(savedWeight, savedPostExposure, savedRedRed, savedBlueRed, savedGreenRed);
        }
        else
        {
            SetVolumeValues(defaultWeight, defaultPostExposure, defaultRedRed, defaultBlueRed, defaultGreenRed);
        }
    }

    public void SwitchToAtticProfile()
    {
        if (volume != null && atticProfile != null)
        {
            volume.profile = atticProfile;
        }
    }

    public void SwitchToDefaultProfile()
    {
        if (volume != null && defaultProfile != null)
        {
            volume.profile = defaultProfile;
        }
    }
}