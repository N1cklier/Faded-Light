using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    [Header("UI элементы")]
    public Image iconImage;
    public TextMeshProUGUI countText;
    public Color color_gray = new Color(0.8f, 0.8f, 0.8f, 1);
    public Color color_yellow = new Color(0.6392157f, 0.5372549f, 0.007843138f, 1);

    [Header("Анимация")]
    public float animationDuration = 0.4f;
    public float scaleFactor = 1.4f;

    private RectTransform rectTransform;
    private Vector3 originalScale;
    private ItemData currentItem;
    private int currentCount = 0;
    private int progress = 0;
    private Coroutine animationCoroutine;


    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
        ClearSlot();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem == null) return;

        UseItem();
    }

    void UseItem()
    {
        if (currentItem == null) return;

        if (currentItem.type == ItemData.ItemType.Stackable && currentItem.itemName == "Battery")
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.AddBattery(player.maxBattery); 

                currentCount--;
                if (currentCount <= 0)
                {
                    ClearSlot();
                }
                else
                {
                    UpdateCount(currentCount);
                }
            }
        }
    }


    public void ClearSlot()
    {
        currentItem = null;
        currentCount = 0;
        progress = 0;

        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.color = Color.clear;
        }

        if (countText != null)
        {
            countText.gameObject.SetActive(false);
        }
    }

    public bool IsEmpty()
    {
        return currentItem == null;
    }

    public void SetItem(ItemData item, int count = 1, int newProgress = 0)
    {
        currentItem = item;
        currentCount = count;
        progress = newProgress;

        UpdateIcon();

        if (countText != null)
        {
            countText.gameObject.SetActive(true);
            countText.text = $"x{count}";

            if (item.type == ItemData.ItemType.Stackable)
            {
                countText.color = (count >= item.maxStack) ? color_yellow : color_gray;
            }
            else if (item.type == ItemData.ItemType.Collectible)
            {
                countText.color = (progress >= item.setSize) ? color_yellow : color_gray;
            }
            else
            {
                countText.color = color_yellow;
            }
        }

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);
        animationCoroutine = StartCoroutine(PlaySlotAnimation());

        StartCoroutine(DelayedFitIcon());
    }

    private IEnumerator DelayedFitIcon()
    {
        yield return null;
        yield return null;
        yield return null;

        Canvas.ForceUpdateCanvases();
        yield return null;

        int attempts = 0;
        while ((rectTransform.rect.width <= 0 || rectTransform.rect.height <= 0) && attempts < 10)
        {
            yield return null;
            attempts++;
        }

        if (currentItem != null && currentItem.icon != null)
        {
            FitIconToSlot(currentItem.icon);
        }
    }

    public void UpdateCount(int newCount)
    {
        if (currentItem == null || currentItem.type != ItemData.ItemType.Stackable)
        {
            return;
        }

        currentCount = newCount;

        if (countText != null)
        {
            countText.text = $"x{newCount}";
            if (newCount < currentItem.maxStack)
            {
                countText.color = color_gray;
            }
            else
            {
                countText.color = color_yellow;
            }
        }
    }

    public void UpdateProgress(int newProgress)
    {
        if (currentItem == null || currentItem.type != ItemData.ItemType.Collectible) return;

        progress = newProgress;
        UpdateIcon();

        if (countText != null)
        {
            countText.text = $"{progress}/{currentItem.setSize}";
            countText.color = (progress >= currentItem.setSize) ? color_yellow : color_gray;
        }

    }

    private void UpdateIcon()
    {
        if (currentItem == null || iconImage == null) return;

        Sprite iconToUse = currentItem.icon;

        if (currentItem.type == ItemData.ItemType.Collectible)
        {
            if (progress >= currentItem.setSize)
            {
                iconToUse = currentItem.completedIcon;
            }
            else if (progress > 0 && currentItem.collectibleProgressIcon != null)
            {
                iconToUse = currentItem.collectibleProgressIcon;
            }
        }

        if (iconToUse != null)
        {
            iconImage.sprite = iconToUse;
            iconImage.color = color_gray;
        }
        else
        {
            iconImage.sprite = null;
            iconImage.color = Color.clear;
        }
    }

    private void FitIconToSlot(Sprite sprite)
    {
        if (sprite == null || rectTransform == null) return;

        float slotWidth = rectTransform.rect.width;
        float slotHeight = rectTransform.rect.height;
        float spriteWidth = sprite.rect.width;
        float spriteHeight = sprite.rect.height;

        float spriteAspect = spriteWidth / spriteHeight;
        float slotAspect = slotWidth / slotHeight;

        float newWidth, newHeight;

        if (spriteAspect > slotAspect)
        {
            newWidth = slotWidth;
            newHeight = newWidth / spriteAspect;
        }
        else
        {
            newHeight = slotHeight;
            newWidth = newHeight * spriteAspect;
        }

        iconImage.rectTransform.sizeDelta = new Vector2(newWidth, newHeight);
        iconImage.rectTransform.anchoredPosition = Vector2.zero;
    }

    private System.Collections.IEnumerator PlaySlotAnimation()
    {
        float timer = 0f;

        while (timer < animationDuration)
        {
            float progress = timer / animationDuration;
            float scale;

            if (progress < 0.5f)
            {
                scale = Mathf.Lerp(0f, scaleFactor, progress * 2f);
            }
            else
            {
                scale = Mathf.Lerp(scaleFactor, 1f, (progress - 0.5f) * 2f);
            }

            rectTransform.localScale = originalScale * scale;
            timer += Time.deltaTime;
            yield return null;
        }

        rectTransform.localScale = originalScale;
    }

    public string GetItemName() => currentItem?.itemName;
    public int GetCurrentCount() => currentCount;
    public int GetProgress() => progress;
}