using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI элементы")]
    public GameObject dialoguePanel;
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;
    public Image backgroundImage;

    [Header("Настройки")]
    public GameObject gameplayUI;
    public PlayerController player;
    public float defaultTypingSpeed = 0.05f;

    [Header("UI для скрытия на разделителях")]
    public GameObject[] uiToHideOnSeparator;

    private Dialogue currentDialogue;
    private int currentLineIndex = 0;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private bool isDialogueActive = false;
    private bool wasDialogueActive = false;
    private Coroutine backgroundFadeCoroutine;
    private bool isSeparatorActive = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
            CanvasGroup cg = dialoguePanel.GetComponent<CanvasGroup>();
            if (cg == null)
                cg = dialoguePanel.AddComponent<CanvasGroup>();
            cg.alpha = 1;
        }
        if (backgroundImage != null)
            backgroundImage.gameObject.SetActive(false);
    }

    void Update()
    {
        if (isDialogueActive && Input.GetMouseButtonDown(0))
        {
            if (InGameMenu.Instance != null && InGameMenu.Instance.IsAnyMenuOpen())
            {
                return;
            }
            NextLine();
        }
    }

    public void StartDialogue(Dialogue dialogue, bool turnOffFlashlight = true)
    {
        if (dialogue == null || dialogue.lines.Count == 0) return;

        MobileInputController[] buttons = FindObjectsOfType<MobileInputController>(true);
        foreach (var btn in buttons)
        {
            btn.ResetButton();
        }

        currentDialogue = dialogue;
        currentLineIndex = 0;
        isDialogueActive = true;

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetDialogueWasActive(true);
            SaveManager.Instance.SetLastActiveDialogue(dialogue.name);
            SaveManager.Instance.Save();
        }
        isDialogueActive = true;

        if (MusicPlayer.Instance != null)
        {
            if (dialogue.dialogueMusic != null)
                MusicPlayer.Instance.SwitchMusic(dialogue.dialogueMusic, 0.5f);
            else
                MusicPlayer.Instance.StopMusicWithFade(1f);
        }

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        if (turnOffFlashlight && player != null && player.flashlight != null && player.flashlight.activeSelf)
        {
            player.ToggleFlashlight();
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            ShowCurrentLine();
        }
    }

    void ShowCurrentLine()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;

        if (currentLineIndex >= currentDialogue.lines.Count)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.lines[currentLineIndex];

        if (line.isSeparator)
        {
            if (line.backgroundImage != null)
            {
                FadeBackground(line.backgroundImage, 0.3f);
            }
            StartCoroutine(SeparatorRoutine(line.separatorDuration, line.separatorCanSkip, line.cannotSkip));
            return;
        }

        string displayName = LocalizationManager.Instance.currentLanguage == LocalizationManager.Language.Russian
        ? line.speakerNameRussian
        : line.speakerNameEnglish;
        speakerNameText.text = displayName;
        speakerNameText.color = line.nameTextColor;
        dialogueText.color = line.dialogueTextColor;

        string displayText;
        if (LocalizationManager.Instance.currentLanguage == LocalizationManager.Language.Russian)
            displayText = !string.IsNullOrEmpty(line.russianText) ? line.russianText : line.text;
        else
            displayText = !string.IsNullOrEmpty(line.englishText) ? line.englishText : line.text;

        if (line.backgroundImage != null)
        {
            FadeBackground(line.backgroundImage, 0.3f);
        }
        else
        {
            FadeBackground(null, 0.3f);
        }

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeText(displayText, line.typingSpeed, line.voiceSound));
    }

    private IEnumerator SeparatorRoutine(float duration, bool canSkip, bool cannotSkip)
    {
        isSeparatorActive = true;

        foreach (GameObject ui in uiToHideOnSeparator)
        {
            if (ui != null)
                ui.SetActive(false);
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }
        isTyping = false;
        dialogueText.text = "";

        float fadeTime = 0.3f;
        CanvasGroup cg = dialoguePanel.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = dialoguePanel.AddComponent<CanvasGroup>();

        float timer = 0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(1, 0, timer / fadeTime);
            yield return null;
        }
        cg.alpha = 0;
        dialoguePanel.SetActive(false);

        float elapsed = 0f;
        while (elapsed < duration && isSeparatorActive)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        foreach (GameObject ui in uiToHideOnSeparator)
        {
            if (ui != null) ui.SetActive(true);
        }

        if (!isSeparatorActive) yield break;

        dialoguePanel.SetActive(true);
        timer = 0f;
        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            cg.alpha = Mathf.Lerp(0, 1, timer / fadeTime);
            yield return null;
        }
        cg.alpha = 1;

        if (backgroundFadeCoroutine != null)
        {
            StopCoroutine(backgroundFadeCoroutine);
            backgroundFadeCoroutine = null;
        }

        currentLineIndex++;
        dialogueText.text = "";
        ShowCurrentLine();

        yield return new WaitForSeconds(0.1f);
        isSeparatorActive = false;
    }

    IEnumerator TypeText(string text, float typingSpeed, AudioClip voiceSound)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;

            if (voiceSound != null)
            {
                SoundPlayer.Instance.Play(voiceSound, 0.3f);
            }

            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void NextLine()
    {
        if (!isDialogueActive) return;

        DialogueLine currentLine = currentDialogue.lines[currentLineIndex];

        if (currentLine.isSeparator && currentLine.separatorCanSkip && !currentLine.cannotSkip)
        {
            StopAllCoroutines();

            CanvasGroup cg = dialoguePanel.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 1;
            dialoguePanel.SetActive(true);

            isSeparatorActive = false;

            foreach (GameObject ui in uiToHideOnSeparator)
            {
                if (ui != null) ui.SetActive(true);
            }

            currentLineIndex++;
            ShowCurrentLine();
            return;
        }

        if (currentLine.isSeparator)
        {
            return;
        }

        if (isTyping && currentLine.cannotSkip)
        {
            return;
        }

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            string fullText = LocalizationManager.Instance.currentLanguage == LocalizationManager.Language.Russian
            ? currentLine.russianText
            : currentLine.englishText;

            dialogueText.text = fullText;
            isTyping = false;

            return;
        }

        currentLineIndex++;
        ShowCurrentLine();
    }

    public void HideDialogue()
    {
        if (isDialogueActive)
        {
            wasDialogueActive = true;
            dialoguePanel.SetActive(false);
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);
            isTyping = false;
        }
    }

    public void ShowDialogue()
    {
        if (wasDialogueActive)
        {
            dialoguePanel.SetActive(true);
            if (currentDialogue != null && currentLineIndex < currentDialogue.lines.Count)
            {
                ShowCurrentLine();
            }
            wasDialogueActive = false;
        }
    }

    public void EndDialogue()
    {
        isDialogueActive = false;
        dialoguePanel.SetActive(false);

        KitchenEvent kitchenEvent = FindObjectOfType<KitchenEvent>();
        if (kitchenEvent == null || !kitchenEvent.IsEventActive)
        {
            if (gameplayUI != null)
                gameplayUI.SetActive(true);
        }

        if (backgroundImage != null)
            backgroundImage.gameObject.SetActive(false);

        if (MusicPlayer.Instance != null)
            MusicPlayer.Instance.StopMusicWithFade(5f);

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetDialogueWasActive(false);
            SaveManager.Instance.SetLastActiveDialogue("");
            SaveManager.Instance.SetDialogueCompleted(true);
            SaveManager.Instance.Save();
        }
    }

    public bool IsDialogueActive()
    {
        return isDialogueActive;
    }
    public bool IsDialogueCompleted()
    {
        return !isDialogueActive;
    }
    public bool IsDialogueWasActive()
    {
        return wasDialogueActive;
    }

    private void FadeBackground(Sprite newSprite, float fadeDuration = 0.5f)
    {
        if (backgroundFadeCoroutine != null)
            StopCoroutine(backgroundFadeCoroutine);

        backgroundFadeCoroutine = StartCoroutine(FadeBackgroundRoutine(newSprite, fadeDuration));
    }

    private IEnumerator FadeBackgroundRoutine(Sprite newSprite, float fadeDuration)
    {
        if (backgroundImage == null) yield break;

        if (newSprite != null && backgroundImage.sprite == newSprite)
        {
            yield break;
        }

        if (newSprite == null)
        {
            float timer = 0f;
            Color startColor = backgroundImage.color;
            Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float t = timer / fadeDuration;
                backgroundImage.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            backgroundImage.gameObject.SetActive(false);
            backgroundImage.sprite = null;
            backgroundFadeCoroutine = null;
            yield break;
        }

        if (backgroundImage.sprite != null && backgroundImage.sprite != newSprite)
        {
            float timer = 0f;
            Color startColor = backgroundImage.color;
            Color endColor = new Color(0, 0, 0, 1f);

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float t = timer / fadeDuration;
                backgroundImage.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            backgroundImage.sprite = newSprite;
            backgroundImage.gameObject.SetActive(true);

            timer = 0f;
            startColor = new Color(0, 0, 0, 1f);
            endColor = new Color(0.3433962f, 0.3433962f, 0.3433962f, 1f);
            backgroundImage.color = startColor;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float t = timer / fadeDuration;
                backgroundImage.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }
        }
        else
        {
            backgroundImage.sprite = newSprite;
            backgroundImage.gameObject.SetActive(true);

            float timer = 0f;
            Color startColor = new Color(0.3433962f, 0.3433962f, 0.3433962f, 0f);
            Color endColor = new Color(0.3433962f, 0.3433962f, 0.3433962f, 1f);
            backgroundImage.color = startColor;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float t = timer / fadeDuration;
                backgroundImage.color = Color.Lerp(startColor, endColor, t);
                yield return null;
            }

            backgroundImage.color = endColor;
        }

        backgroundFadeCoroutine = null;
    }

    public void SetDialogueLine(int lineIndex)
    {
        if (lineIndex > 0 && lineIndex < currentDialogue.lines.Count)
        {
            currentLineIndex = lineIndex;
            ShowCurrentLine();
        }
    }

    public string GetCurrentDialogueName()
    {
        return currentDialogue != null ? currentDialogue.name : "";
    }

    public int GetCurrentLineIndex()
    {
        return currentLineIndex;
    }
}