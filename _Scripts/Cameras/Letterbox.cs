using UnityEngine;
using UnityEngine.UI;

public class Letterbox : MonoBehaviour
{
    public float targetAspect = 16f / 9f;
    private static Letterbox instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        CreateBars();
    }

    void CreateBars()
    {
        float currentAspect = (float)Screen.width / (float)Screen.height;

        foreach (Transform child in transform)
        {
            if (child.name.Contains("LetterboxBar"))
                Destroy(child.gameObject);
        }

        if (currentAspect > targetAspect)
        {
            float barWidth = (1f - (targetAspect / currentAspect)) / 2f;
            CreateBar(Vector2.zero, new Vector2(barWidth, 1f), "LeftBar");
            CreateBar(new Vector2(1f - barWidth, 0f), new Vector2(1f, 1f), "RightBar");
        }
        else if (currentAspect < targetAspect)
        {
            float barHeight = (1f - (currentAspect / targetAspect)) / 2f;
            CreateBar(Vector2.zero, new Vector2(1f, barHeight), "TopBar");
            CreateBar(new Vector2(0f, 1f - barHeight), new Vector2(1f, 1f), "BottomBar");
        }
    }

    void CreateBar(Vector2 anchorMin, Vector2 anchorMax, string name)
    {
        GameObject bar = new GameObject("LetterboxBar_" + name);
        bar.transform.SetParent(transform, false);

        RectTransform rect = bar.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = bar.AddComponent<Image>();
        image.color = Color.black;
    }
}