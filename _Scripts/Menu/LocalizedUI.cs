using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LocalizedUI : MonoBehaviour
{
    public string key;
    private TMP_Text text;
    private Text legacyText;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        if (text == null) legacyText = GetComponent<Text>();
        UpdateText();
    }

    public void UpdateText()
    {
        string localized = LocalizationManager.Instance.GetText(key);
        if (text != null) text.text = localized;
        if (legacyText != null) legacyText.text = localized;
    }
}