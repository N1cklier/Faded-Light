using UnityEngine;
using System.Collections;

public class DoorTeleport : MonoBehaviour
{
    [Header("Точка для кнопки руки")]
    public Transform handPositionPoint;

    [Header("Куда телепортировать")]
    public Transform teleportTarget;

    [Header("Камера для переключения")]
    public Transform cameraTarget;

    [Header("Настройки персонажа после телепортации")]
    public bool lookRightAfterTeleport = true;

    [Header("Настройки")]
    public GameObject handButtonPrefab;
    public float teleportDelay = 0.2f;
    public AudioClip doorSound;
    public float doorVolume = 0.2f;

    [Header("Анимация перехода")]
    public bool useFadeTransition = true;
    public float fadeDuration = 0.5f;

    [Header("Блокировка")]
    public bool isLocked = false;
    public bool isUnlocker = false;
    public DoorUnlockSystem unlockSystem;

    private GameObject currentHandButton;
    private bool playerInRange = false;
    private AudioSource audioSource;

    void Start()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        if (doorSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = doorVolume;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            CreateHandButton();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            DestroyHandButton();
        }
    }

    void CreateHandButton()
    {
        if (handButtonPrefab == null || currentHandButton != null) return;

        currentHandButton = Instantiate(handButtonPrefab);

        if (handPositionPoint != null)
        {
            currentHandButton.transform.position = handPositionPoint.position;
        }
        else
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                currentHandButton.transform.position = col.bounds.center + Vector3.up * 1.5f;
            }
            else
            {
                currentHandButton.transform.position = transform.position + Vector3.up * 2f;
            }
        }

        HandInteraction handInteraction = currentHandButton.GetComponent<HandInteraction>();
        if (handInteraction != null)
        {
            handInteraction.SetupDoor(this);
        }

        SpriteRenderer renderer = currentHandButton.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingLayerName = "Characters";
            renderer.sortingOrder = 0;
        }
    }

    void DestroyHandButton()
    {
        if (currentHandButton != null)
        {
            Destroy(currentHandButton);
            currentHandButton = null;
        }
    }

    public void TeleportPlayer()
    {
        MobileInputController[] buttons = FindObjectsOfType<MobileInputController>(true);
        foreach (var btn in buttons)
        {
            btn.ResetButton();
        }

        if (!playerInRange) return;
        if (isLocked) return;
        if (PlayerController.IsPlayerDead) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return;
        if (!CanInteract()) return;

        PlayerController playerController = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (playerController != null && playerController.isDead)
        {
            playerController.StopAllCoroutines();
            playerController.isDead = false;
            PlayerController.ResetPlayerDeadFlag();
            playerController.enabled = true;

            if (playerController.gameOverUI != null)
                playerController.gameOverUI.SetActive(false);
            if (playerController.gameplayUI != null)
                playerController.gameplayUI.SetActive(true);
        }

        DestroyHandButton();

        if (doorSound != null)
            SoundPlayer.Instance.Play(doorSound, doorVolume);

        StartCoroutine(PerformTeleportation());
    }

    private IEnumerator PerformTeleportation()
    {
        if (gameObject.name.Contains("Attic") && !gameObject.name.Contains("Exit"))
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("AtticLevel");
            yield break;
        }


        if (useFadeTransition && ScreenFader.Instance != null)
        {
            yield return StartCoroutine(ScreenFader.Instance.FadeOut(0.5f));
        }
        else
        {
            yield return new WaitForSeconds(teleportDelay);
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && teleportTarget != null)
        {
            player.transform.position = teleportTarget.position;
        }

        if (gameObject.name.Contains("AtticExit"))
        {
            yield break;
        }

        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.SetFacingDirection(lookRightAfterTeleport);
            }
        }

        if (isUnlocker && unlockSystem != null)
        {
            unlockSystem.UnlockDoorA();
        }

        ApathyMonster monster = FindObjectOfType<ApathyMonster>();
        if (monster != null)
        {
            if (teleportTarget.name.Contains("Kitchen"))
            {
                monster.UnlockCorridor1();
            }

            if (teleportTarget.name.Contains("Corridor 2"))
            {
                monster.UnlockCorridor2();
            }

            if (gameObject.name.Contains("Corridor 2 2"))
            {
                monster.ForceSpawnAtCorridor2();
            }

            if (teleportTarget.name.Contains("Hall"))
            {
                monster.UnlockHall();
                monster.ForceMoveToHall();
            }
        }

        if (cameraTarget != null && CameraManager.Instance != null)
        {
            CameraManager.Instance.SetCameraInstant(cameraTarget);
            CameraManager.Instance.StopFollowingPlayer();
        }

        if (useFadeTransition && ScreenFader.Instance != null)
        {
            yield return StartCoroutine(ScreenFader.Instance.FadeIn(0.5f));
        }
    }

    public bool CanInteract()
    {
        if (PlayerController.IsPlayerDead) return false;
        if (isLocked) return false;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return false;

        KitchenEvent kitchenEvent = FindObjectOfType<KitchenEvent>();
        if (kitchenEvent != null && kitchenEvent.IsEventActive) return false;

        return playerInRange;
    }

    public void SetLocked(bool locked)
    {
        if (!locked && isLocked == false) return;

        bool stateChanged = (isLocked != locked);
        isLocked = locked;

        if (currentHandButton != null)
        {
            HandInteraction hand = currentHandButton.GetComponent<HandInteraction>();
            if (hand != null) hand.SetLocked(locked);
        }

        if (stateChanged && !locked && SaveManager.Instance != null)
        {
            SaveManager.Instance.Save();
        }
    }

}