using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using UnityEngine.SceneManagement;

public class GuitarLightFollower : MonoBehaviour
{
    public static GuitarLightFollower Instance;

    [Header("Настройки")]
    public float fadeDuration = 2f;

    private Light2D guitarWorldLight;
    private Light2D playerLight;
    private Light2D staticGuitarLight;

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
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindLights();
        StartCoroutine(DelayedUpdate());
    }

    void Start()
    {
        FindLights();
        StartCoroutine(DelayedUpdate());
    }

    void FindLights()
    {
        GameObject guitarLightObj = GameObject.Find("GuitarLight");
        if (guitarLightObj != null) guitarWorldLight = guitarLightObj.GetComponent<Light2D>();

        GameObject playerLightObj = GameObject.Find("PlayerLight");
        if (playerLightObj == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Transform child = player.transform.Find("PlayerLight");
                if (child != null) playerLightObj = child.gameObject;
            }
        }

        if (playerLightObj != null)
        {
            playerLight = playerLightObj.GetComponent<Light2D>();
            if (playerLight != null)
            {
                playerLightObj.SetActive(true);
            }
        }

        GameObject staticLightObj = GameObject.Find("StaticGuitarLight");
        if (staticLightObj != null) staticGuitarLight = staticLightObj.GetComponent<Light2D>();
    }

    IEnumerator DelayedUpdate()
    {
        yield return null;
        yield return null;
        yield return null;
        UpdateLightState();
    }

    public void UpdateLightState()
    {
        if (SaveManager.Instance == null) return;

        bool guitarCollected = SaveManager.Instance.IsGuitarCollected();
        bool guitarDelivered = SaveManager.Instance.IsGuitarDelivered();

        if (!guitarCollected && !guitarDelivered)
        {
            StartCoroutine(FadeLight(guitarWorldLight, 1f));
            StartCoroutine(FadeLight(playerLight, 0f));
            StartCoroutine(FadeLight(staticGuitarLight, 0f));
        }
        else if (guitarCollected && !guitarDelivered)
        {
            if (playerLight != null)
            {
                if (!playerLight.gameObject.activeSelf)
                    playerLight.gameObject.SetActive(true);
                StartCoroutine(FadeLight(playerLight, 1f));
            }
            StartCoroutine(FadeLight(guitarWorldLight, 0f));
            StartCoroutine(FadeLight(staticGuitarLight, 0f));
        }
        else if (guitarDelivered)
        {
            StartCoroutine(FadeLight(guitarWorldLight, 0f));
            StartCoroutine(FadeLight(playerLight, 0f));
            StartCoroutine(FadeLight(staticGuitarLight, 1f));
        }
    }

    private IEnumerator FadeLight(Light2D light, float targetIntensity)
    {
        if (light == null) yield break;

        if (light.gameObject == null) yield break;

        Light2D lightRef = light;
        if (lightRef == null) yield break;

        float startIntensity = lightRef.intensity;
        float elapsed = 0f;

        if (targetIntensity > 0 && !lightRef.gameObject.activeSelf)
        {
            lightRef.gameObject.SetActive(true);
            lightRef.intensity = 0f;
            startIntensity = 0f;
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            if (lightRef == null || lightRef.gameObject == null) yield break;

            lightRef.intensity = Mathf.Lerp(startIntensity, targetIntensity, t);
            yield return null;
        }

        if (lightRef != null)
            lightRef.intensity = targetIntensity;

        if (targetIntensity <= 0.01f && lightRef != null && lightRef.gameObject != null && lightRef.gameObject.activeSelf)
        {
            lightRef.gameObject.SetActive(false);
        }
    }
}