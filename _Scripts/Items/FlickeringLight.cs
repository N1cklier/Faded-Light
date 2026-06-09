using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlickeringLight : MonoBehaviour
{
    [Header("Настройки мерцания")]
    public float minIntensity = 0.4f;
    public float maxIntensity = 0.6f;
    public float flickerSpeed = 10f;

    private Light2D light2DComponent;
    private float startIntensity;

    void Start()
    {
        light2DComponent = GetComponent<Light2D>();
        if (light2DComponent == null)
        {
            enabled = false;
            return;
        }

        startIntensity = light2DComponent.intensity;
    }

    void Update()
    {
        if (light2DComponent == null) return;
        light2DComponent.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.PingPong(Time.time * flickerSpeed, 1f));
    }
}