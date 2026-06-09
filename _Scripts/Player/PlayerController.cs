using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("UI")]
    public GameObject gameplayUI;
    public GameObject gameOverUI;

    [Header("Настройки движения")]
    public float speed = 0.5f;
    private float moveDirection = 0f;

    [Header("Система фонаря")]
    public GameObject flashlight;
    public Transform flashlightAnchorRight;
    public Transform flashlightAnchorLeft;
    public GameObject beamTrigger;
    private Transform currentAnchor;

    [Header("Система батареи")]
    public float maxBattery = 100f;
    public float drainRate = 5f;
    public UnityEngine.UI.Slider batterySlider;
    public float currentBattery;
    private bool isLightOn = false;

    [Header("Система смерти")]
    public TMP_Text gameOverText1;
    public TMP_Text gameOverText2;
    public UnityEngine.UI.Button retryButton;
    public bool isDead = false;
    public static bool IsPlayerDead { get; private set; }
    public static void ResetPlayerDeadFlag()
    {
        IsPlayerDead = false;
    }

    [Header("Звуки")]
    public AudioClip deathSound;
    public AudioClip flashlightClickSound;
    public AudioClip gameOverSound;

    [Header("Чит-режим")]
    private float originalSpeed;
    private float originalDrainRate;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;
    public bool isInvincible = false;
    private Vector3 originalGuitarPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        startPosition = transform.position;

        if (CameraManager.Instance != null && CameraManager.Instance.startCamera != null)
        {
            CameraManager.Instance.SetCameraInstant(CameraManager.Instance.startCamera);
        }

        if (flashlight != null) flashlight.SetActive(false);
        if (beamTrigger != null) beamTrigger.SetActive(false);
        currentAnchor = flashlightAnchorRight;

        currentBattery = maxBattery;
        if (batterySlider != null) batterySlider.value = currentBattery;

        if (retryButton != null) retryButton.onClick.AddListener(RetryGame);

        if (gameOverUI != null) gameOverUI.SetActive(false);
        if (gameOverText1 != null) gameOverText1.gameObject.SetActive(false);
        if (gameOverText2 != null) gameOverText2.gameObject.SetActive(false);
        if (retryButton != null) retryButton.gameObject.SetActive(false);

        IsPlayerDead = false;

        originalSpeed = speed;
        originalDrainRate = drainRate;

        GameObject guitar = GameObject.Find("Guitar");
        if (guitar != null)
        {
            originalGuitarPosition = guitar.transform.position;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (Mathf.Abs(moveDirection) > 0.1f)
        {
            Vector2 velocity = rb.velocity;
            velocity.x = moveDirection * speed;
            rb.velocity = velocity;
        }
        else
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }

        if (animator != null)
        {
            animator.SetBool("IsWalking", Mathf.Abs(moveDirection) > 0.1f);
        }

        if (moveDirection > 0.1f)
        {
            spriteRenderer.flipX = false;
            currentAnchor = flashlightAnchorRight;
        }
        else if (moveDirection < -0.1f)
        {
            spriteRenderer.flipX = true;
            currentAnchor = flashlightAnchorLeft;
        }

        UpdateFlashlightPosition();

        if (isLightOn && currentBattery > 0)
        {
            currentBattery -= drainRate * Time.deltaTime;
            if (currentBattery <= 0)
            {
                currentBattery = 0;
                ToggleFlashlight();
            }

            if (batterySlider != null)
            {
                batterySlider.value = currentBattery;
            }
        }
    }

    public void SetMoveDirection(float direction)
    {
        moveDirection = direction;
    }

    public void UpdateFlashlightPosition()
    {
        if (flashlight == null || currentAnchor == null) return;

        flashlight.transform.SetParent(currentAnchor, false);
        flashlight.transform.localPosition = Vector3.zero;

        float rotation = currentAnchor == flashlightAnchorRight ? -90f : 90f;
        flashlight.transform.localEulerAngles = new Vector3(0f, 0f, rotation);

        if (beamTrigger != null && beamTrigger.activeSelf)
        {
            beamTrigger.transform.SetParent(flashlight.transform, false);
            beamTrigger.transform.localPosition = Vector3.zero;
        }
    }

    public void ToggleFlashlight()
    {
        if (isDead) return;

        if (!isLightOn && currentBattery <= 0) return;

        if (flashlightClickSound != null)
            SoundPlayer.Instance.Play(flashlightClickSound);

        isLightOn = !isLightOn;

        if (flashlight != null) flashlight.SetActive(isLightOn);
        if (beamTrigger != null) beamTrigger.SetActive(isLightOn);
    }

    public void AddBattery(float amount)
    {
        currentBattery = Mathf.Min(currentBattery + amount, maxBattery);
        if (batterySlider != null)
        {
            batterySlider.value = currentBattery;
        }
    }

    public void Die()
    {
        if (isDead) return;

        moveDirection = 0f;

        // Сбрасываем кнопки
        MobileInputController[] buttons = FindObjectsOfType<MobileInputController>(true);
        foreach (var btn in buttons)
        {
            btn.ResetButton();
        }

        // Сбрасываем все предметы на места (кроме гитары, её обработаем отдельно)
        InteractableItem[] allItems = FindObjectsOfType<InteractableItem>();
        foreach (InteractableItem item in allItems)
        {
            if (item.IsCollected() && item.itemData != null && item.itemData.itemName != "Guitar")
            {
                item.ResetItem();
            }
        }

        // Удаляем ключ
        InventoryManager.Instance.RemoveItem("Key");

        // Сбрасываем ключ в ванной
        BathroomPuzzle bathroom = FindObjectOfType<BathroomPuzzle>();
        if (bathroom != null)
        {
            bathroom.keyCollected = false;
            bathroom.ResetPuzzleState();
        }

        // Останавливаем шёпоты
        if (WhisperSound.Instance != null)
            WhisperSound.Instance.StopImmediate();

        // Сбрасываем Volume
        if (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarDelivered() && !SaveManager.Instance.IsKeyCollected())
        {
            if (VolumeController.Instance != null)
                VolumeController.Instance.ResetToDefault();
        }

        // Восстанавливаем гитару после смерти
        if (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarDelivered())
        {
            // Останавливаем звук гитары
            if (GuitarHumSound.Instance != null)
                GuitarHumSound.Instance.StopImmediate();

            // Выключаем режим монстра
            ApathyMonster monster = FindObjectOfType<ApathyMonster>();
            if (monster != null)
            {
                monster.SetGuitarMode(false);
            }

            // Сбрасываем флаги
            SaveManager.Instance.SetGuitarCollected(false);
            InventoryManager.Instance.RemoveItem("Guitar");

            // Восстанавливаем гитару на сцене
            StartCoroutine(RestoreGuitarAfterDeath());
        }

        // Обновляем активаторы
        ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
        foreach (var activator in activators)
        {
            activator.ForceUpdate();
        }

        // Звук смерти
        if (deathSound != null)
            SoundPlayer.Instance.Play(deathSound);

        isDead = true;
        IsPlayerDead = true;
        enabled = false;

        // Выход из мини-игры
        BathroomPuzzle bathroomPuzzle = FindObjectOfType<BathroomPuzzle>();
        if (bathroomPuzzle != null && bathroomPuzzle.IsInPuzzle())
        {
            bathroomPuzzle.ExitPuzzle();
        }

        // Отключаем UI
        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // Выключаем фонарик
        if (flashlight != null) flashlight.SetActive(false);
        if (beamTrigger != null) beamTrigger.SetActive(false);

        // Анимация смерти
        if (animator != null)
        {
            animator.Play("Hero_Dying_Apathy", 0, 0f);
        }

        // Закрываем диалог, если был
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive())
        {
            DialogueManager.Instance.EndDialogue();
            SaveManager.Instance.SetDialogueWasActive(false);
            SaveManager.Instance.SetLastActiveDialogue("");
        }

        // Отключаем коллайдеры блобов
        GameObject[] allBlobs = GameObject.FindGameObjectsWithTag("ApathyBlob");
        foreach (GameObject blob in allBlobs)
        {
            Collider2D col = blob.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }

        StartCoroutine(ShowGameOverScreen());
    }

    private IEnumerator RestoreGuitarAfterDeath()
    {
        yield return null;
        yield return null;
        yield return null;

        if (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarDelivered())
        {
            // Ищем гитару среди всех объектов
            GameObject guitarObj = null;
            InteractableItem[] allItems = FindObjectsOfType<InteractableItem>(true);
            foreach (InteractableItem item in allItems)
            {
                if (item.itemData != null && item.itemData.itemName == "Guitar")
                {
                    guitarObj = item.gameObject;
                    break;
                }
            }

            if (guitarObj != null)
            {
                guitarObj.SetActive(true);
                InteractableItem item = guitarObj.GetComponent<InteractableItem>();
                if (item != null)
                {
                    item.isCollected = false;
                    item.ResetItem();
                }
            }   
        }

        if (GuitarLightFollower.Instance != null)
            GuitarLightFollower.Instance.UpdateLightState();
    }

    IEnumerator ShowGameOverScreen()
    {
        yield return new WaitUntil(() =>
        {
            if (animator == null) return true;
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
            return state.IsName("Hero_Dying_Apathy") && state.normalizedTime >= 1f;
        });

        if (gameOverText1 != null)
            gameOverText1.gameObject.SetActive(true);

        if (gameOverText2 != null)
            gameOverText2.gameObject.SetActive(true);

        if (gameOverSound != null)
            SoundPlayer.Instance.PlayInterrupt(gameOverSound);

        if (retryButton != null)
            retryButton.gameObject.SetActive(true);
    }

    void RetryGame()
    {
        isDead = false;
        IsPlayerDead = false;
        enabled = true;

        transform.position = startPosition;

        StartCoroutine(InvincibilityFrames(2f));

        if (gameplayUI != null)
            gameplayUI.SetActive(true);

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        if (gameOverText1 != null) gameOverText1.gameObject.SetActive(false);
        if (gameOverText2 != null) gameOverText2.gameObject.SetActive(false);
        if (retryButton != null) retryButton.gameObject.SetActive(false);

        GameObject[] allBlobs = GameObject.FindGameObjectsWithTag("ApathyBlob");
        foreach (GameObject blob in allBlobs)
        {
            Collider2D col = blob.GetComponent<Collider2D>();
            if (col != null) col.enabled = true;
        }

        if (animator != null)
        {
            animator.Play("Hero_Idle", 0, 0f);
        }

        currentBattery = maxBattery;
        if (batterySlider != null) batterySlider.value = currentBattery;

        if (gameOverText1 != null) gameOverText1.gameObject.SetActive(false);
        if (gameOverText2 != null) gameOverText2.gameObject.SetActive(false);
        if (retryButton != null) retryButton.gameObject.SetActive(false);

        if (isLightOn)
        {
            if (flashlight != null) flashlight.SetActive(false);
            if (beamTrigger != null) beamTrigger.SetActive(false);
            isLightOn = false;
        }

        moveDirection = 0f;
        StartCoroutine(RestoreCameraAfterDelay());
    }

    public IEnumerator InvincibilityFrames(float duration)
    {
        isInvincible = true;
        yield return new WaitForSeconds(duration);
        isInvincible = false;
    }

    private IEnumerator RestoreCameraAfterDelay()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        if (CameraManager.Instance != null && CameraManager.Instance.startCamera != null)
        {
            CameraManager.Instance.SetCameraInstant(CameraManager.Instance.startCamera);
        }
    }

    public void ActivateCheats()
    {
        speed = 1f;
        drainRate = 0f;
        Debug.Log($"ActivateCheats: speed={speed}, drainRate={drainRate}");
    }

    public void DeactivateCheats()
    {
        speed = originalSpeed;
        drainRate = originalDrainRate;
        Debug.Log($"DeactivateCheats: speed={speed}, drainRate={drainRate}");
    }

    public void SetFacingDirection(bool lookRight)
    {
        if (lookRight)
        {
            spriteRenderer.flipX = false;
            currentAnchor = flashlightAnchorRight;
        }
        else
        {
            spriteRenderer.flipX = true;
            currentAnchor = flashlightAnchorLeft;
        }
        UpdateFlashlightPosition();
    }
}