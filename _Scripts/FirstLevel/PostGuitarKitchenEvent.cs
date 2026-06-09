using UnityEngine;
using System.Collections;
using UnityEngine.Rendering.Universal;

public class PostGuitarKitchenEvent : MonoBehaviour
{
    [Header("Настройки")]
    public ApathyMonster monster;
    public Transform monsterStartPoint;
    public Camera kitchenCamera;
    public Transform cameraStartPoint;
    public Transform cameraEndPoint;
    public Light2D fridgeLight;
    public GameObject fridgeAudioZone;
    public Dialogue finalDialogue;

    [Header("Задержки")]
    public float delayBeforeEvent = 1f;
    public float cameraMoveDuration = 1f;
    public float cameraHoldDuration = 4f;
    public float cameraReturnDuration = 1f;

    [Header("UI для скрытия во время ивента")]
    public GameObject[] uiToHideDuringEvent;

    private bool eventTriggered = false;
    private PlayerController player;
    private bool wasFlashlightOn = false;
    private bool wasFollowingPlayer = false;
    private SpriteRenderer monsterSprite;
    private Animator monsterAnimator;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        if (monster != null && monsterStartPoint != null)
        {
            monster.transform.position = monsterStartPoint.position;
            monster.enabled = false;
            monsterSprite = monster.GetComponent<SpriteRenderer>();
            monsterAnimator = monster.GetComponent<Animator>();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (eventTriggered) return;
        if (!other.CompareTag("Player")) return;

        if (SaveManager.Instance != null && SaveManager.Instance.IsPostGuitarEventDone())
        {
            return;
        }

        eventTriggered = true;
        StartCoroutine(EventSequence());
    }

    IEnumerator EventSequence()
    {
        // Скрываем UI
        foreach (GameObject ui in uiToHideDuringEvent)
        {
            if (ui != null)
                ui.SetActive(false);
        }

        // Выключаем фонарик
        if (player != null && player.flashlight != null && player.flashlight.activeSelf)
        {
            wasFlashlightOn = true;
            player.ToggleFlashlight();
        }

        // Отключаем управление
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

        // Отключаем слежение камеры
        if (CameraManager.Instance != null)
        {
            wasFollowingPlayer = CameraManager.Instance.IsFollowingPlayer();
            CameraManager.Instance.StopFollowingPlayer();
        }

        // Активируем монстра
        if (monster != null)
        {
            if (!monster.gameObject.activeSelf)
                monster.gameObject.SetActive(true);

            SpriteRenderer monsterSprite = monster.GetComponent<SpriteRenderer>();
            if (monsterSprite != null)
            {
                monsterSprite.flipX = false;
            }

            if (monsterAnimator != null)
            {
                monsterAnimator.Play("ApathyMonsterIdle");
            }
        }

        yield return new WaitForSeconds(delayBeforeEvent);

        monster.gameObject.SetActive(true);

        // Атака монстра
        if (monsterAnimator != null)
        {
            monsterAnimator.Play("ApathyMonsterAttack");
        }

        if (monster != null && monster.chaseSound != null)
        {
            SoundPlayer.Instance.Play(monster.chaseSound, 0.8f);
        }

        // Движение камеры к монстру
        Vector3 cameraStartPos = cameraStartPoint.position;
        Vector3 cameraEndPos = cameraEndPoint.position;

        if (kitchenCamera != null)
        {
            // Камера летит к монстру
            yield return StartCoroutine(MoveKitchenCamera(cameraStartPos, cameraEndPos, cameraMoveDuration));

            // Отключаем всё, что может её двигать
            if (CameraManager.Instance != null)
                CameraManager.Instance.enabled = false;

            // Отключаем все CameraZone
            CameraZone[] zones = FindObjectsOfType<CameraZone>();
            foreach (var zone in zones)
            {
                zone.enabled = false;
                var col = zone.GetComponent<Collider2D>();
                if (col != null) col.enabled = false;
            }

            // Ждём
            float endTime = Time.time + cameraHoldDuration;
            while (Time.time < endTime)
            {
                yield return null;
            }

            // Включаем обратно
            if (CameraManager.Instance != null)
                CameraManager.Instance.enabled = true;
            foreach (var zone in zones)
            {
                zone.enabled = true;
                var col = zone.GetComponent<Collider2D>();
                if (col != null) col.enabled = true;
            }

            // Камера возвращается к игроку
            yield return StartCoroutine(MoveKitchenCamera(kitchenCamera.transform.position, cameraStartPos, cameraReturnDuration));
        }

        // Исчезновение монстра
        if (monsterSprite != null)
        {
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
        }

        // Диалог
        if (finalDialogue != null)
        {
            DialogueManager.Instance.StartDialogue(finalDialogue, false);
            yield return new WaitUntil(() => !DialogueManager.Instance.IsDialogueActive());
        }

        // Выключаем холодильник
        if (fridgeLight != null)
        {
            fridgeLight.intensity = 0f;
        }

        if (fridgeAudioZone != null)
        {
            fridgeAudioZone.SetActive(false);
        }

        // Включаем управление
        if (player != null)
        {
            player.enabled = true;
            if (wasFlashlightOn && player.flashlight != null && !player.flashlight.activeSelf)
            {
                player.ToggleFlashlight();
            }
        }

        // Восстанавливаем слежение камеры
        if (CameraManager.Instance != null && wasFollowingPlayer)
        {
            CameraZone currentZone = FindCurrentCameraZone();
            if (currentZone != null)
            {
                currentZone.ActivateCameraZone();
            }
        }

        // Восстанавливаем UI
        foreach (GameObject ui in uiToHideDuringEvent)
        {
            if (ui != null) ui.SetActive(true);
        }

        // Открываем двери в холл
        DoorTeleport[] allDoors = FindObjectsOfType<DoorTeleport>();
        foreach (DoorTeleport door in allDoors)
        {
            if ((door.gameObject.name.Contains("Door Trigger Corridor 1 3") || door.gameObject.name.Contains("Door Trigger Hall 1")) && door.isLocked)
            {
                door.SetLocked(false);
            }
        }

        // Закрываем дверь Door Trigger Cabinet 2
        foreach (DoorTeleport door in allDoors)
        {
            if (door.gameObject.name.Contains("Door Trigger Cabinet 2"))
                door.SetLocked(true);
        }

        // Сохраняем
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SetPostGuitarEventDone(true);
            SaveManager.Instance.SetMonsterDead(true);
            SaveManager.Instance.Save();
        }
    }

    IEnumerator MoveKitchenCamera(Vector3 from, Vector3 to, float duration)
    {
        if (kitchenCamera == null) yield break;

        float timer = 0f;
        kitchenCamera.transform.position = from;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            kitchenCamera.transform.position = Vector3.Lerp(from, to, t);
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