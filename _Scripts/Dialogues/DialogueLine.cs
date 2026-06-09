using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public bool isSeparator = false;
    public float separatorDuration = 5f;
    public bool separatorCanSkip = false;
    public bool cannotSkip = false;
    public string speakerName;
    public string speakerNameRussian;
    public string speakerNameEnglish;
    public string text;
    public string russianText;
    public string englishText;
    public Color nameTextColor = Color.black;
    public Color dialogueTextColor = new Color(0.5254902f, 0.3137255f, 0f, 1f);
    public AudioClip voiceSound;
    public Sprite backgroundImage;
    public bool hideUI = false;
    public float typingSpeed = 0.06f;
}