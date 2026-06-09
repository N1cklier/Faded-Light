using UnityEngine.SceneManagement;
using UnityEngine;

public class InGameMenu : MonoBehaviour
{
    public static InGameMenu Instance;
    public GameObject gameplayUI;
    public GameObject menuPanel;
    public GameObject settingsPanel;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
    }

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public bool IsAnyMenuOpen()
    {
        return (menuPanel != null && menuPanel.activeSelf) ||
               (settingsPanel != null && settingsPanel.activeSelf);
    }

    public void ToggleMenu()
    {
        if (menuPanel == null) return;

        bool isActive = !menuPanel.activeSelf;
        menuPanel.SetActive(isActive);
        Time.timeScale = isActive ? 0 : 1;

        if (gameplayUI != null)
            gameplayUI.SetActive(!isActive);

        if (isActive && DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive())
        {
            DialogueManager.Instance.HideDialogue();
        }
        else if (!isActive && DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueWasActive())
        {
            DialogueManager.Instance.ShowDialogue();
        }
    }

    public void OnContinue()
    {
        ToggleMenu();
    }

    public void OnSettings()
    {
        if (settingsPanel != null)
        {
            menuPanel.SetActive(false);
            settingsPanel.SetActive(true);
        }
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1;

        if (WhisperSound.Instance != null)
            WhisperSound.Instance.StopWithFadeOut();

        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive())
        {
            string dialogueName = DialogueManager.Instance.GetCurrentDialogueName();
            SaveManager.Instance.SetDialogueWasActive(true);
            SaveManager.Instance.SetLastActiveDialogue(dialogueName);
        }
        else
        {
            SaveManager.Instance.SetDialogueWasActive(false);
            SaveManager.Instance.SetLastActiveDialogue("");
        }
        SaveManager.Instance.Save();

        if (MusicPlayer.Instance != null)
            MusicPlayer.Instance.StopMusicWithFade(0.5f);

        if (GuitarHumSound.Instance != null)
            GuitarHumSound.Instance.StopWithFadeOut();
        if (WhisperSound.Instance != null)
            WhisperSound.Instance.StopWithFadeOut();

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.OnBeforeSceneLoad -= SwitchVolumeToDefault;
            ScreenFader.Instance.OnBeforeSceneLoad += SwitchVolumeToDefault;

            ScreenFader.Instance.FadeToScene("MainMenu");
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void SwitchVolumeToDefault()
    {
        if (VolumeController.Instance != null)
            VolumeController.Instance.SwitchToDefaultProfile();
    }

    public void OnExit()
    {
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.Save();
        }
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OnBackFromSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            menuPanel.SetActive(true);
        }
    }
}