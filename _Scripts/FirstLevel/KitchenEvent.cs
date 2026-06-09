using UnityEngine;
using System.Collections;

public class KitchenEvent : MonoBehaviour
{
    [Header("Настройки")]
    public ApathyMonster monster;
    public Transform monsterStartPoint;
    public Transform monsterRunEndPoint;
    public Camera kitchenCamera;
    public Transform cameraStartPoint;
    public Transform cameraEndPoint;

    [Header("Диалоги")]
    public Dialogue firstDialogue;
    public Dialogue secondDialogue;

    [Header("Задержки")]
    public float delayBeforeFirstDialogue = 2f;
    public float cameraMoveDuration = 2f;
    public float cameraHoldDuration = 2f;
    public float cameraReturnDuration = 1f;

    [Header("UI для скрытия")]
    public GameObject[] uiToHideDuringEvent;

    private bool eventTriggered = false;
    private PlayerController player;
    private bool wasFlashlightOn = false;
    private bool wasFollowingPlayer = false;
    private SpriteRenderer monsterSprite;
    private Animator monsterAnimator;

    public bool IsEventActive { get; private set; } = false;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        if (monster != null && monsterStartPoint != null)
        {
            monster.transform.position = monsterStartPoint.position;
            monster.enabled = false;

            monsterSprite = monster.GetComponent<SpriteRenderer>();
            monsterAnimator = monster.GetComponent<Animator>();

            if (monsterSprite != null)
            {
                monsterSprite.flipX = true;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (eventTriggered) return;
        if (!other.CompareTag("Player")) return;

        if (SaveManager.Instance != null && SaveManager.Instance.IsKitchenEventDone())
        {
            return;
        }

        eventTriggered = true;
        StartCoroutine(KitchenEventSequence());
    }

    IEnumerator KitchenEventSequence()
    {
        IsEventActive = true;

        foreach (GameObject ui in uiToHideDuringEvent)
        {
            if (ui != null)
                ui.SetActive(false);
        }

        if (player != null && player.flashlight != null)
        {
            wasFlashlightOn = player.flashlight.activeSelf;
            if (wasFlashlightOn)
            {
                player.ToggleFlashlight();
            }
        }

        if (player != null)
        {
            player.SetMoveDirection(0);
            player.enabled = false;

            Animator playerAnimator = player.GetComponent<Animator>();
            if (playerAnimator != null)
            {
                playerAnimator.SetBool("IsWalking", false);
                playerAnimator.Play("Hero_Idle", 0, 0f);
            }

            SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
            if (playerSprite != null)
            {
                playerSprite.flipX = false;
            }
        }

        if (CameraManager.Instance != null)
        {
            wasFollowingPlayer = CameraManager.Instance.IsFollowingPlayer();
            CameraManager.Instance.StopFollowingPlayer();
        }

        if (monsterSprite != null)
        {
            monsterSprite.flipX = true;
        }

        if (monsterAnimator != null)
        {
            monsterAnimator.Play("ApathyMonsterFullIdle");
        }

        if (monster != null && !monster.gameObject.activeSelf)
        {
            monster.gameObject.SetActive(true);
        }

        if (monsterAnimator != null && !monsterAnimator.gameObject.activeSelf)
        {
            monsterAnimator.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(delayBeforeFirstDialogue);

        if (firstDialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(firstDialogue);
            yield return new WaitUntil(() => !DialogueManager.Instance.IsDialogueActive());
        }

        if (monsterSprite != null)
        {
            monsterSprite.flipX = true;
        }

        if (monsterAnimator != null)
        {
            monsterAnimator.Play("ApathyMonsterAttack");
        }

        if (monster != null && monster.chaseSound != null)
        {
            SoundPlayer.Instance.Play(monster.chaseSound, 0.8f);
        }

        Vector3 cameraStartPos = cameraStartPoint.position;
        Vector3 cameraEndPos = cameraEndPoint.position;

        if (kitchenCamera != null)
        {
            StartCoroutine(MoveKitchenCamera(cameraStartPos, cameraEndPos, cameraMoveDuration));
            yield return StartCoroutine(RunMonsterAndWait());
        }

        yield return new WaitForSeconds(cameraHoldDuration);

        if (kitchenCamera != null && cameraStartPoint != null)
        {
            yield return StartCoroutine(MoveKitchenCamera(kitchenCamera.transform.position, cameraStartPos, cameraReturnDuration));
        }

        if (monsterAnimator != null)
        {
            monsterAnimator.Play("ApathyMonsterIdle");
        }

        float fadeTimer = 0f;
        float fadeDuration = 0.5f;
        Color originalColor = monsterSprite.color;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            float t = fadeTimer / fadeDuration;
            Color newColor = originalColor;
            newColor.a = Mathf.Lerp(1, 0, t);
            monsterSprite.color = newColor;
            yield return null;
        }

        monster.gameObject.SetActive(false);

        if (secondDialogue != null && DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(secondDialogue);
            yield return new WaitUntil(() => !DialogueManager.Instance.IsDialogueActive());
        }

        if (monster != null)
        {
            monster.kitchenUnlocked = true;
            monster.corridor1Unlocked = true;
            monster.InitializeSpawnPoints();

            Color resetColor = monsterSprite.color;
            resetColor.a = 1;
            monsterSprite.color = resetColor;

            monster.gameObject.SetActive(true);
            monster.enabled = true;
            monster.StartCoroutine(monster.StartIdleRoutine());
        }

        if (player != null)
        {
            player.enabled = true;

            player.SetFacingDirection(true);

            player.SetMoveDirection(0);

            if (wasFlashlightOn && player.flashlight != null && !player.flashlight.activeSelf)
            {
                player.ToggleFlashlight();
            }
        }

        if (CameraManager.Instance != null && wasFollowingPlayer)
        {
            CameraZone currentCameraZone = FindCurrentCameraZone();
            if (currentCameraZone != null)
            {
                currentCameraZone.ActivateCameraZone();
            }
        }

        IsEventActive = false;

        foreach (GameObject ui in uiToHideDuringEvent)
        {
            if (ui != null) ui.SetActive(true);
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetKitchenEventDone();
            SaveManager.Instance.Save();
        }

        ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
        foreach (var activator in activators)
        {
            activator.ForceUpdate();
        }
    }

    IEnumerator RunMonsterAndWait()
    {
        if (monster == null || monsterRunEndPoint == null) yield break;

        float runTime = 0f;
        Vector3 startPos = monster.transform.position;
        Vector3 endPos = monsterRunEndPoint.position;
        float runDuration = Vector2.Distance(startPos, endPos) / monster.chaseSpeed;

        while (runTime < runDuration)
        {
            runTime += Time.deltaTime;
            float t = runTime / runDuration;
            monster.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        monster.transform.position = endPos;
    }

    IEnumerator MoveKitchenCamera(Vector3 from, Vector3 to, float duration)
    {
        if (kitchenCamera == null) yield break;

        float timer = 0f;
        Vector3 startPos = from;
        Vector3 endPos = to;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            kitchenCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        kitchenCamera.transform.position = to;
    }

    CameraZone FindCurrentCameraZone()
    {
        CameraZone[] zones = FindObjectsOfType<CameraZone>();
        foreach (CameraZone zone in zones)
        {
            Collider2D zoneCollider = zone.GetComponent<Collider2D>();
            if (zoneCollider != null && zoneCollider.OverlapPoint(player.transform.position))
            {
                return zone;
            }
        }
        return null;
    }
}