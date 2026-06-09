using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MobileInputController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("“ип кнопки")]
    public ButtonType buttonType;

    [Header("—прайты")]
    public Sprite normalSprite; 
    public Sprite pressedSprite;
    public Sprite availableSprite;

    [Header("—сылки")]
    private Image buttonImage;
    private PlayerController player;

    private bool isPressed = false;

    public enum ButtonType { Left, Right, Hand, Flashlight, Settings }

    void Start()
    {
        buttonImage = GetComponent<Image>();
        player = FindObjectOfType<PlayerController>();

        if (buttonImage != null && normalSprite != null)
            buttonImage.sprite = normalSprite;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (buttonType == ButtonType.Left)
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            {
                OnPointerDown(null);
            }
            if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.LeftArrow))
            {
                OnPointerUp(null);
            }
        }

        else if (buttonType == ButtonType.Right)
        {
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                OnPointerDown(null);
            }
            if (Input.GetKeyUp(KeyCode.D) || Input.GetKeyUp(KeyCode.RightArrow))
            {
                OnPointerUp(null);
            }
        }

        else if (buttonType == ButtonType.Flashlight && (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Space)))
        {
            OnPointerDown(null);
            OnPointerUp(null);
        }
#endif
        if (!isPressed) return;

        if (buttonType == ButtonType.Left && player != null)
        {
            player.SetMoveDirection(-1);
        }
        else if (buttonType == ButtonType.Right && player != null)
        {
            player.SetMoveDirection(1);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;

        if (buttonImage != null && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }

        if (buttonType == ButtonType.Flashlight && player != null)
        {
            player.ToggleFlashlight();
        }
        else if (buttonType == ButtonType.Settings)
        {
            InGameMenu menu = FindObjectOfType<InGameMenu>();
            if (menu != null)
            {
                menu.ToggleMenu();
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;

        if (player != null && (buttonType == ButtonType.Left || buttonType == ButtonType.Right))
        {
            player.SetMoveDirection(0);
        }

        if (buttonType != ButtonType.Settings)
        {
            bool anyItemInRange = CheckForNearbyItems();
            if (buttonImage != null)
            {
                if (buttonType == ButtonType.Hand && anyItemInRange)
                {
                    buttonImage.sprite = availableSprite;
                }
                else
                {
                    buttonImage.sprite = normalSprite;
                }
            }
        }
        else
        {
            if (buttonImage != null && normalSprite != null)
                buttonImage.sprite = normalSprite;
        }
    }

    bool CheckForNearbyItems()
    {
        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (var item in allItems)
        {
            if (item.CanInteract())
                return true;
        }
        return false;
    }

    public void ResetButton()
    {
        isPressed = false;
        if (buttonImage != null && normalSprite != null)
            buttonImage.sprite = normalSprite;

        if ((buttonType == ButtonType.Left || buttonType == ButtonType.Right) && player != null)
        {
            player.SetMoveDirection(0);
        }
    }

    public enum HandState { Disabled, Available, Active }
}