using UnityEngine;
using System.Collections.Generic;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;

    public enum Language { Russian, English }
    public Language currentLanguage = Language.English;

    [System.Serializable]
    public class LocalizedText
    {
        public string key;
        public string russian;
        public string english;
    }

    public List<LocalizedText> localizedTexts = new List<LocalizedText>();
    private Dictionary<string, string> russianDict = new Dictionary<string, string>();
    private Dictionary<string, string> englishDict = new Dictionary<string, string>();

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

        string savedLang = PlayerPrefs.GetString("Language", "English");
        currentLanguage = savedLang == "English" ? Language.English : Language.Russian;

        foreach (var text in localizedTexts)
        {
            russianDict[text.key] = text.russian;
            englishDict[text.key] = text.english;
        }
    }

    public string GetText(string key)
    {
        if (currentLanguage == Language.Russian)
            return russianDict.ContainsKey(key) ? russianDict[key] : key;
        else
            return englishDict.ContainsKey(key) ? englishDict[key] : key;
    }

    public void SetLanguage(Language lang)
    {
        currentLanguage = lang;
        PlayerPrefs.SetString("Language", lang == Language.English ? "English" : "Russian");
        PlayerPrefs.Save();

        UpdateAllUITexts();
    }

    private void UpdateAllUITexts()
    {
        LocalizedUI[] uis = FindObjectsOfType<LocalizedUI>(true);
        foreach (var ui in uis)
        {
            ui.UpdateText();
        }
    }
}