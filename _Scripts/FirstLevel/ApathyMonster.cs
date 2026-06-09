using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ApathyMonster : MonoBehaviour
{
    [Header("Точки появления")]
    private Transform lastSpawnPoint;

    [Header("Динамические точки спавна")]
    public Transform kitchenSpawnPoint;
    public Transform corridor1SpawnPoint;
    public Transform corridor2SpawnPoint;
    public Transform hallSpawnPoint;
    public Transform cabinetSpawnPoint;


    public bool kitchenUnlocked = true;
    public bool corridor1Unlocked = false;
    public bool corridor2Unlocked = false;
    public bool hallUnlocked = false;
    public bool cabinetUnlocked = false;
    private List<Transform> availableSpawnPoints = new List<Transform>();

    private Transform forcedNextSpawnPoint = null;

    [Header("Настройки движения")]
    public float chaseSpeed = 0.6f;
    public Vector2 detectionSize = new Vector2(3f, 1.5f);
    public Vector2 detectionOffset = new Vector2(0f, 0.5f);
    public float stopDistance = 0.5f;
    public float attackAnimationLength = 3f;

    [Header("Анимация")]
    public Animator animator;
    public float idleAnimationLength = 9f;

    [Header("Защита после появления")]
    public float spawnProtectionTime = 4f;

    [Header("Время возрождения")]
    public float respawnDelay = 9f;

    [Header("Звуки")]
    public AudioClip spawnSound;
    public AudioClip chaseSound;

    [Header("Зона слышимости")]
    public float soundRadius = 5f;

    private SpriteRenderer spriteRenderer;
    private Collider2D monsterCollider;
    private Transform player;

    private enum MonsterState { Idle, Chasing, AttackFinished, Disappearing }
    private MonsterState currentState = MonsterState.Idle;

    private GameObject flashlightObject;
    private bool hasReachedPlayer = false;
    private bool attackFinished = false;
    private bool isProtectionActive = false;

    public bool corridor2ForcedOnce = false;
    public bool hallForcedOnce = false;

    private bool isForcedTeleport = false;
    private bool isGuitarMode = false;
    public bool IsGuitarModeActive()
    {
        return isGuitarMode;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        monsterCollider = GetComponent<Collider2D>();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            PlayerController playerController = player.GetComponent<PlayerController>();
            flashlightObject = playerController?.flashlight;
        }

        InitializeSpawnPoints();
        if (SaveManager.Instance != null && !SaveManager.Instance.IsKitchenEventDone())
        {
            enabled = false;
            return;
        }

        if (SaveManager.Instance != null && SaveManager.Instance.IsMonsterDead())
        {
            gameObject.SetActive(false);
            enabled = false;
            return;
        }

        StartCoroutine(IdleRoutine(false));
    }

    public void InitializeSpawnPoints()
    {
        availableSpawnPoints.Clear();

        if (kitchenSpawnPoint != null && kitchenUnlocked)
            availableSpawnPoints.Add(kitchenSpawnPoint);
        if (corridor1SpawnPoint != null && corridor1Unlocked)
            availableSpawnPoints.Add(corridor1SpawnPoint);
        if (corridor2SpawnPoint != null && corridor2Unlocked)
            availableSpawnPoints.Add(corridor2SpawnPoint);
        if (hallSpawnPoint != null && hallUnlocked)
            availableSpawnPoints.Add(hallSpawnPoint);
        if (cabinetSpawnPoint != null && cabinetUnlocked)
            availableSpawnPoints.Add(cabinetSpawnPoint);
    }

    public void UnlockCorridor1()
    {
        if (!corridor1Unlocked && corridor1SpawnPoint != null)
        {
            corridor1Unlocked = true;
            InitializeSpawnPoints();
            if (SaveManager.Instance != null) SaveManager.Instance.Save();
        }
    }

    public void UnlockCorridor2()
    {
        if (!corridor2Unlocked && corridor2SpawnPoint != null)
        {
            corridor2Unlocked = true;
            InitializeSpawnPoints();
        }
    }

    public void UnlockHall()
    {
        if (!hallUnlocked && hallSpawnPoint != null)
        {
            hallUnlocked = true;
            InitializeSpawnPoints();
        }
    }

    public void ForceSpawnAtCorridor2()
    {
        if (!corridor2ForcedOnce && corridor2SpawnPoint != null)
        {
            ForceTeleportToPoint(corridor2SpawnPoint);
            corridor2ForcedOnce = true;
        }
        else if (corridor2SpawnPoint != null && !corridor2ForcedOnce)
        {
            transform.position = corridor2SpawnPoint.position;
            if (animator != null)
            {
                animator.Rebind();
                animator.Play("ApathyMonsterIdle", 0, 0f);
            }
            corridor2ForcedOnce = true;
        }
    }

    public void ForceMoveToHall()
    {
        if (!hallForcedOnce && hallSpawnPoint != null)
        {
            ForceTeleportToPoint(hallSpawnPoint);
            hallForcedOnce = true;
        }
        else if (hallSpawnPoint != null && !hallForcedOnce)
        {
            transform.position = hallSpawnPoint.position;
            if (animator != null)
            {
                animator.Rebind();
                animator.Play("ApathyMonsterIdle", 0, 0f);
            }
            hallForcedOnce = true;
        }
    }

    Transform GetNextSpawnPoint()
    {
        if (forcedNextSpawnPoint != null)
        {
            Transform result = forcedNextSpawnPoint;
            forcedNextSpawnPoint = null;
            return result;
        }

        if (availableSpawnPoints.Count == 0) return null;

        List<Transform> validPoints = new List<Transform>(availableSpawnPoints);
        if (lastSpawnPoint != null && validPoints.Count > 1)
            validPoints.Remove(lastSpawnPoint);

        return validPoints[Random.Range(0, validPoints.Count)];
    }

    IEnumerator SpawnRoutine()
    {
        Transform targetPoint = GetNextSpawnPoint();
        if (targetPoint == null) yield break;

        lastSpawnPoint = targetPoint;

        if (player != null && spawnSound != null)
        {
            float oldDistance = Vector2.Distance(transform.position, player.position);
            if (oldDistance <= soundRadius)
            {
                SoundPlayer.Instance.Play(spawnSound, 1f);
            }
        }

        transform.position = targetPoint.position;

        if (player != null && spawnSound != null)
        {
            float newDistance = Vector2.Distance(transform.position, player.position);
            if (newDistance <= soundRadius)
            {
                SoundPlayer.Instance.Play(spawnSound, 1f);
            }
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("ApathyMonsterIdle", 0, 0f);
        }

        isProtectionActive = true;
        StartCoroutine(ProtectionTimer(spawnProtectionTime));

        currentState = MonsterState.Idle;
    }

    IEnumerator ProtectionTimer(float duration)
    {
        yield return new WaitForSeconds(duration);
        isProtectionActive = false;
        CheckPlayerCollision();
    }

    bool IsPlayerInDetectionZone()
    {
        if (player == null) return false;

        Vector2 monsterPos = transform.position;
        Vector2 playerPos = player.position;

        Rect detectionRect = new Rect(
            monsterPos.x - detectionSize.x / 2 + detectionOffset.x,
            monsterPos.y - detectionSize.y / 2 + detectionOffset.y,
            detectionSize.x,
            detectionSize.y
        );

        return detectionRect.Contains(playerPos);
    }

    bool IsFlashlightOn()
    {
        return flashlightObject != null && flashlightObject.activeInHierarchy;
    }

    bool ShouldStartChasing()
    {
        if (isProtectionActive) return false;

        if (isGuitarMode)
            return IsPlayerInDetectionZone();

        return IsFlashlightOn() && IsPlayerInDetectionZone();
    }

    IEnumerator IdleRoutine(bool isFirstSpawn)
    {
        if (isFirstSpawn && !isForcedTeleport)
        {
            yield return StartCoroutine(SpawnRoutine());
        }
        isForcedTeleport = false;

        while (currentState == MonsterState.Idle)
        {
            if (!isFirstSpawn)
            {
                yield return StartCoroutine(SpawnRoutine());
            }
            isFirstSpawn = false;

            float waitTime = isGuitarMode ? 2f : idleAnimationLength;

            if (animator != null)
            {
                animator.enabled = true;
                animator.Play("ApathyMonsterIdle", 0, 0f);
            }

            float timer = 0f;
            while (timer < waitTime && currentState == MonsterState.Idle)
            {
                timer += Time.deltaTime;
                yield return null;
            }
        }
    }

    void StartChasing()
    {
        if (currentState == MonsterState.Chasing) return;

        currentState = MonsterState.Chasing;
        hasReachedPlayer = false;
        attackFinished = false;
        StopAllCoroutines();

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("ApathyMonsterAttack", 0, 0f);
        }

        if (chaseSound != null)
        {
            SoundPlayer.Instance.Play(chaseSound, 0.8f);
        }

        StartCoroutine(AttackTimer());
    }

    IEnumerator AttackTimer()
    {
        yield return new WaitForSeconds(attackAnimationLength);

        if (currentState == MonsterState.Chasing)
        {
            attackFinished = true;
            hasReachedPlayer = true;

            if (monsterCollider != null)
                monsterCollider.enabled = false;

            StartDisappearing();
        }
    }

    void Update()
    {
        if (currentState == MonsterState.Idle && ShouldStartChasing())
        {
            StartChasing();
            return;
        }

        switch (currentState)
        {
            case MonsterState.Idle:
                UpdateIdle();
                break;
            case MonsterState.Chasing:
                UpdateChasing();
                break;
        }
    }

    void CheckPlayerCollision()
    {
        if (player == null) return;
        if (monsterCollider == null) return;

        Collider2D playerCollider = player.GetComponent<Collider2D>();
        if (playerCollider != null && monsterCollider.IsTouching(playerCollider))
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null && !pc.isDead)
            {
                pc.Die();
            }
        }
    }

    void UpdateIdle()
    {
        if (player == null || spriteRenderer == null) return;

        if (IsPlayerInDetectionZone())
        {
            float dir = player.position.x > transform.position.x ? 1f : -1f;
            spriteRenderer.flipX = dir > 0;
        }
    }

    void UpdateChasing()
    {
        if (player == null || attackFinished) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= stopDistance && !hasReachedPlayer)
        {
            hasReachedPlayer = true;

            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null && !pc.isDead && !isProtectionActive)
                pc.Die();
        }

        if (!hasReachedPlayer && !attackFinished)
        {
            float directionToPlayer = player.position.x > transform.position.x ? 1f : -1f;

            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = directionToPlayer > 0;
            }

            transform.Translate(Vector2.right * directionToPlayer * chaseSpeed * Time.deltaTime);
        }
    }

    void StartDisappearing()
    {
        currentState = MonsterState.Disappearing;
        StartCoroutine(RespawnRoutine());
    }

    IEnumerator RespawnRoutine()
    {
        float fadeTimer = 0f;
        float fadeDuration = 0.5f;

        while (fadeTimer < fadeDuration)
        {
            fadeTimer += Time.deltaTime;
            SetAlpha(Mathf.Lerp(1f, 0f, fadeTimer / fadeDuration));
            yield return null;
        }
        SetAlpha(0f);

        yield return new WaitForSeconds(respawnDelay);

        currentState = MonsterState.Idle;
        attackFinished = false;
        hasReachedPlayer = false;
        SetAlpha(1f);

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
            animator.Play("ApathyMonsterIdle", 0, 0f);
        }

        if (monsterCollider != null)
            monsterCollider.enabled = true;

        isProtectionActive = true;
        StartCoroutine(ProtectionTimer(spawnProtectionTime));

        StartCoroutine(IdleRoutine(true));
    }

    void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isProtectionActive) return;

        if (currentState != MonsterState.Disappearing && currentState != MonsterState.AttackFinished && other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null && !pc.isDead)
                pc.Die();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 center = (Vector2)transform.position + detectionOffset;
        Gizmos.DrawWireCube(center, detectionSize);

        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawWireSphere(transform.position, soundRadius);
    }

    public IEnumerator StartIdleRoutine()
    {
        return IdleRoutine(false);
    }

    public void ForceTeleportToPoint(Transform spawnPoint)
    {
        if (spawnPoint == null) return;

        isForcedTeleport = true;
        StopAllCoroutines();

        currentState = MonsterState.Idle;
        attackFinished = false;
        hasReachedPlayer = false;

        if (!enabled)
        {
            enabled = true;
            gameObject.SetActive(true);
        }

        transform.position = spawnPoint.position;

        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f;
            spriteRenderer.color = color;
        }

        if (monsterCollider != null)
            monsterCollider.enabled = true;

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
            animator.Play("ApathyMonsterIdle", 0, 0f);
        }

        isProtectionActive = true;
        StartCoroutine(ProtectionTimer(spawnProtectionTime));

        StartCoroutine(IdleRoutine(true));
    }

    public void ActivateAfterLoad()
    {
        if (enabled) return;

        enabled = true;
        StartCoroutine(IdleRoutine(false));
    }

    public void ResetLastSpawnPoint()
    {
        lastSpawnPoint = null;
    }

    public void SetGuitarMode(bool active)
    {
        isGuitarMode = active;

        if (isGuitarMode)
        {
            if (!cabinetUnlocked)
            {
                cabinetUnlocked = true;
                InitializeSpawnPoints();
            }

            spawnProtectionTime = 2f;
            respawnDelay = 4.5f;
        }
        else
        {
            if (cabinetUnlocked)
            {
                cabinetUnlocked = false;
                InitializeSpawnPoints();
            }
            spawnProtectionTime = 4f;
            respawnDelay = 9f;
        }
    }

    public void ForceSpawnInCurrentRoom(CameraZone.RoomType roomType)
    {
        if (SaveManager.Instance != null && SaveManager.Instance.IsMonsterDead())
            return;

        StopAllCoroutines();

        Transform spawnPoint = GetSpawnPointForRoom(roomType);
        if (spawnPoint == null) return;

        transform.position = spawnPoint.position;
        lastSpawnPoint = spawnPoint;

        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("ApathyMonsterIdle", 0, 0f);
        }

        isProtectionActive = true;
        StartCoroutine(ProtectionTimer(spawnProtectionTime));
        currentState = MonsterState.Idle;

        StartCoroutine(IdleRoutine(false));
    }

    private Transform GetSpawnPointForRoom(CameraZone.RoomType roomType)
    {
        switch (roomType)
        {
            case CameraZone.RoomType.Kitchen: return kitchenSpawnPoint;
            case CameraZone.RoomType.Corridor1: return corridor1SpawnPoint;
            case CameraZone.RoomType.Corridor2: return corridor2SpawnPoint;
            case CameraZone.RoomType.Hall: return hallSpawnPoint;
            case CameraZone.RoomType.Cabinet: return cabinetSpawnPoint;
            case CameraZone.RoomType.Default:
            default:
                return GetNextSpawnPoint();
        }
    }
}