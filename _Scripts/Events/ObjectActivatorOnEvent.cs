using UnityEngine;
using System.Collections;

public class ObjectActivatorOnEvent : MonoBehaviour
{
    [Header("Что активировать")]
    public GameObject[] objectsToActivate;
    public GameObject[] objectsToDeactivate;

    [Header("Условие")]
    public ActivationCondition condition;

    public enum ActivationCondition
    {
        KitchenEventDone,
        GuitarDelivered,
        KeyCollected,
        GuitarInInventory
    }

    private bool isInitialized = false;

    void Start()
    {
        StartCoroutine(DelayedCheck());
    }

    IEnumerator DelayedCheck()
    {
        yield return null;
        yield return null;
        isInitialized = true;
        CheckAndApply();
    }

    void CheckAndApply()
    {
        bool shouldActivate = false;

        if (SaveManager.Instance == null) return;

        switch (condition)
        {
            case ActivationCondition.KitchenEventDone:
                shouldActivate = SaveManager.Instance.IsKitchenEventDone();
                break;
            case ActivationCondition.GuitarDelivered:
                shouldActivate = SaveManager.Instance.IsGuitarDelivered();
                break;
            case ActivationCondition.KeyCollected:
                shouldActivate = SaveManager.Instance.IsKeyCollected();
                break;
            case ActivationCondition.GuitarInInventory:
                shouldActivate = SaveManager.Instance.IsGuitarCollected() && !SaveManager.Instance.IsGuitarDelivered();
                break;
        }

        if (shouldActivate)
        {
            foreach (GameObject obj in objectsToActivate)
            {
                if (obj != null) obj.SetActive(true);
            }
        }

        if (shouldActivate)
        {
            foreach (GameObject obj in objectsToDeactivate)
            {
                if (obj != null) obj.SetActive(false);
            }
        }
    }

    public void ForceUpdate()
    {
        if (isInitialized)
            CheckAndApply();
    }

    void OnEnable()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.OnGuitarCollected += HandleGuitarCollected;
        }
    }

    void OnDisable()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.OnGuitarCollected -= HandleGuitarCollected;
        }
    }

    void HandleGuitarCollected()
    {
        if (condition == ActivationCondition.GuitarInInventory)
        {
            CheckAndApply();
        }
    }
}