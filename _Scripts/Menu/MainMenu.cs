using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button continueButton;
    public GameObject menuPanel;
    public GameObject settingsPanel;

    void Start()
    {
        UpdateContinueButton();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (MusicPlayer.Instance != null)
        {
            MusicPlayer.Instance.PlayMainMenuMusic();
        }
    }

    void Update()
    {
        UpdateContinueButton();
    }

    void UpdateContinueButton()
    {
        if (continueButton == null) return;

        bool hasSave = SaveManager.Instance != null && SaveManager.Instance.HasSave();

        if (hasSave)
        {
            continueButton.interactable = true;
            continueButton.GetComponent<Image>().color = Color.white;
        }
        else
        {
            continueButton.interactable = false;
            continueButton.GetComponent<Image>().color = Color.gray;
        }
    }

    public void OnNewGame()
    {
        if (ScreenFader.Instance != null && ScreenFader.Instance.IsTransitioning())
        {
            return;
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.NewGame();
        }

        if (ScreenFader.Instance != null)
        {
            ScreenFader.Instance.FadeToScene("FirstLevel");
        }
        else
        {
            SceneManager.LoadScene("FirstLevel");
        }
    }

    public void OnContinue()
    {
        if (ScreenFader.Instance != null && ScreenFader.Instance.IsTransitioning())
        {
            return;
        }

        if (SaveManager.Instance != null && SaveManager.Instance.HasSave())
        {
            SaveManager.Instance.Continue();
        }
        else
        {
            OnNewGame();
        }
    }

    public void OnSettings()
    {
        if (settingsPanel != null)
        {
            menuPanel.SetActive(false);
            settingsPanel.SetActive(true);
        }
    }

    public void OnBackFromSettings()
    {
        if (settingsPanel != null)
        {
            menuPanel.SetActive(true);
            settingsPanel.SetActive(false);
        }
    }

    public void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}