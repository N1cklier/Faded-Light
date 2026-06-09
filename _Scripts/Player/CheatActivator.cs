using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class CheatActivator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Настройки")]
    public string normalText = "'Faded Light' alpha demo";
    public string cheatText = "Bonuses activated";

    private TMP_Text tmpText;
    private Text legacyText;
    private bool isCheatMode = false;
    private bool isPressing = false;
    private float pressStartTime = 0f;
    private float requiredPressTime = 5f;
    private float doubleClickTime = 0.3f;
    private float lastClickTime = 0f;

    void Start()
    {
        tmpText = GetComponent<TMP_Text>();
        if (tmpText == null) legacyText = GetComponent<Text>();
        UpdateText();
    }

    void Update()
    {
        if (isPressing)
        {
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Stationary)
            {
                if (Time.time - pressStartTime >= requiredPressTime)
                {
                    ActivateCheatMode();
                    isPressing = false;
                }
            }
            else if (Input.GetMouseButton(0))
            {
                if (Time.time - pressStartTime >= requiredPressTime)
                {
                    ActivateCheatMode();
                    isPressing = false;
                }
            }
            else
            {
                isPressing = false;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isCheatMode)
        {
            isPressing = true;
            pressStartTime = Time.time;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isCheatMode)
        {
            float currentTime = Time.time;
            if (currentTime - lastClickTime < doubleClickTime)
            {
                DeactivateCheatMode();
            }
            lastClickTime = currentTime;
        }

        isPressing = false;
    }

    void ActivateCheatMode()
    {
        if (isCheatMode) return;

        isCheatMode = true;
        UpdateText();

        SceneManager.sceneLoaded += OnSceneLoaded;
        TryActivateCheats();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        TryActivateCheats();
    }

    void TryActivateCheats()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.ActivateCheats();
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void DeactivateCheatMode()
    {
        if (!isCheatMode) return;

        isCheatMode = false;
        UpdateText();

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.DeactivateCheats();
        }
    }

    void UpdateText()
    {
        string textToShow = isCheatMode ? cheatText : normalText;
        if (tmpText != null) tmpText.text = textToShow;
        if (legacyText != null) legacyText.text = textToShow;
    }
}