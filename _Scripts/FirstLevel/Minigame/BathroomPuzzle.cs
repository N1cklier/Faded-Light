using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class BathroomPuzzle : MonoBehaviour
{
    [Header("Камеры")]
    public Camera outsideCamera;
    public Camera minigameCamera;

    [Header("Кнопка выхода")]
    public GameObject exitHandButtonPrefab;
    public Transform exitButtonPosition;

    [Header("Спавн пузырей")]
    public GameObject bubblePrefab;
    public Transform[] spawnPoints;
    public float minSpawnDelay = 1f;
    public float maxSpawnDelay = 5f;
    public int keyBubbleChance = 8;
    public float bubbleRadius = 0.7f;
    public int maxConcurrentBubbles = 8;

    [Header("Ключ")]
    public ItemData keyItem;
    public int minBubblesBeforeKey = 5;

    [Header("Звуки")]
    public AudioClip[] painSounds;
    private AudioSource painAudioSource;

    [Header("UI")]
    public GameObject gameplayUI;

    public bool keyCollected = false;
    private List<GameObject> activeBubbles = new List<GameObject>();
    private bool isInPuzzle = false;
    private GameObject currentExitButton;
    private List<Coroutine> pointCoroutines = new List<Coroutine>();
    private int totalBubblesSpawned = 0;
    private bool keyDialoguePlayed = false;

    void Start()
    {
        painAudioSource = gameObject.AddComponent<AudioSource>();
        if (AudioManager.Instance != null)
            painAudioSource.outputAudioMixerGroup = AudioManager.Instance.soundsGroup;
        painAudioSource.loop = false;
        painAudioSource.volume = 0.7f;

        CreateExitButton();
        if (currentExitButton != null)
            currentExitButton.SetActive(false);

        ResetPuzzleState();
    }

    public void ResetPuzzleState()
    {
        isInPuzzle = false;
        keyCollected = false;
        totalBubblesSpawned = 0;
        keyDialoguePlayed = false;

        if (painAudioSource.isPlaying)
            painAudioSource.Stop();

        foreach (GameObject bubble in activeBubbles)
        {
            if (bubble != null) Destroy(bubble);
        }
        activeBubbles.Clear();

        if (pointCoroutines.Count > 0)
        {
            foreach (Coroutine cor in pointCoroutines)
            {
                if (cor != null) StopCoroutine(cor);
            }
            pointCoroutines.Clear();
        }
    }

    void Update()
    {
        if (!isInPuzzle || keyCollected) return;
        activeBubbles.RemoveAll(b => b == null);
    }

    public void EnterPuzzle()
    {
        if (isInPuzzle) return;
        if (keyCollected) return;
        if (SaveManager.Instance != null && !SaveManager.Instance.IsGuitarDelivered()) return;
        if (InGameMenu.Instance != null && InGameMenu.Instance.IsAnyMenuOpen()) return;

        MobileInputController[] buttons = FindObjectsOfType<MobileInputController>(true);
        foreach (var btn in buttons)
        {
            btn.ResetButton();
        }

        ResetPuzzleState();
        isInPuzzle = true;

        if (gameplayUI != null)
            gameplayUI.SetActive(false);

        CameraZone[] zones = FindObjectsOfType<CameraZone>();
        foreach (CameraZone zone in zones)
            zone.enabled = false;

        if (outsideCamera != null)
            outsideCamera.gameObject.SetActive(false);

        if (minigameCamera != null)
            minigameCamera.gameObject.SetActive(true);

        if (currentExitButton != null)
            currentExitButton.SetActive(true);

        foreach (Transform point in spawnPoints)
            pointCoroutines.Add(StartCoroutine(SpawnAtPoint(point)));
    }

    IEnumerator SpawnAtPoint(Transform spawnPoint)
    {
        while (!keyCollected && isInPuzzle)
        {
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);

            if (activeBubbles.Count >= maxConcurrentBubbles) continue;

            bool pointOccupied = false;
            foreach (GameObject existing in activeBubbles)
            {
                if (existing == null) continue;
                if (Vector2.Distance(spawnPoint.position, existing.transform.position) < 0.1f)
                {
                    pointOccupied = true;
                    break;
                }
            }
            if (pointOccupied) continue;

            bool keyAlreadyExists = false;
            foreach (GameObject existing in activeBubbles)
            {
                if (existing != null)
                {
                    Bubble bs = existing.GetComponent<Bubble>();
                    if (bs != null && bs.HasKey())
                    {
                        keyAlreadyExists = true;
                        break;
                    }
                }
            }

            bool hasKey = false;
            if (!keyCollected && !keyAlreadyExists && totalBubblesSpawned >= minBubblesBeforeKey)
            {
                if (Random.Range(0, keyBubbleChance) == 0)
                    hasKey = true;
            }

            GameObject newBubble = Instantiate(bubblePrefab, spawnPoint.position, Quaternion.identity);
            Bubble bubbleScript = newBubble.GetComponent<Bubble>();
            if (bubbleScript != null)
            {
                bubbleScript.Setup(this, hasKey);
                bubbleScript.keyItem = keyItem;
            }

            activeBubbles.Add(newBubble);
            totalBubblesSpawned++;
            StartCoroutine(RemoveBubbleFromListAfterDelay(newBubble, 2.1f));
        }
    }

    IEnumerator RemoveBubbleFromListAfterDelay(GameObject bubble, float delay)
    {
        yield return new WaitForSeconds(delay);
        RemoveBubbleFromList(bubble);
    }

    public void RemoveBubbleFromList(GameObject bubble)
    {
        if (activeBubbles.Contains(bubble))
            activeBubbles.Remove(bubble);
    }

    public void OnWaterAreaPressed()
    {
        if (!isInPuzzle || keyCollected) return;

        if (!painAudioSource.isPlaying && painSounds != null && painSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, painSounds.Length);
            painAudioSource.clip = painSounds[randomIndex];
            painAudioSource.Play();
        }
    }

    public void OnKeyCollected()
    {
        keyCollected = true;
        keyDialoguePlayed = false;

        VolumeController.Instance.ApplyKeyEffect();

        foreach (GameObject bubble in activeBubbles)
        {
            if (bubble != null) Destroy(bubble);
        }
        activeBubbles.Clear();

        StopAllCoroutines();
        pointCoroutines.Clear();

        BathroomTrigger trigger = FindObjectOfType<BathroomTrigger>();
        if (trigger != null)
            trigger.UpdateButtonState();

        ExitPuzzle();

        if (WhisperSound.Instance != null)
            WhisperSound.Instance.PlayWithFadeIn();

        ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
        foreach (var activator in activators)
        {
            activator.ForceUpdate();
        }

        if (SaveManager.Instance != null)
            SaveManager.Instance.Save();
    }

    void CreateExitButton()
    {
        if (exitHandButtonPrefab == null || exitButtonPosition == null) return;

        currentExitButton = Instantiate(exitHandButtonPrefab, exitButtonPosition.position, Quaternion.identity);
        HandInteraction hand = currentExitButton.GetComponent<HandInteraction>();
        if (hand != null)
        {
            hand.SetupExit(this);
            hand.SetLocked(false);
        }

        SpriteRenderer renderer = currentExitButton.GetComponent<SpriteRenderer>();
        if (renderer != null && hand != null && hand.availableSprite != null)
            renderer.sprite = hand.availableSprite;
    }

    public void ExitPuzzle()
    {
        isInPuzzle = false;

        if (keyCollected && !keyDialoguePlayed)
        {
            keyDialoguePlayed = true;

            if (DialogueManager.Instance != null && DialogueManager.Instance.gameplayUI != null)
                DialogueManager.Instance.gameplayUI.SetActive(false);

            Dialogue keyDialogue = Resources.Load<Dialogue>("Dialogues/KeyCollectedDialogue");
            if (keyDialogue != null && DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(keyDialogue, false);
                StartCoroutine(WaitForDialogueThenRestoreUI());
            }
        }

        if (painAudioSource.isPlaying)
            painAudioSource.Stop();

        if (currentExitButton != null)
        {
            HandInteraction hand = currentExitButton.GetComponent<HandInteraction>();
            if (hand != null)
            {
                hand.SetLocked(false);
                hand.ResetState();
            }
            currentExitButton.SetActive(false);
        }

        if (gameplayUI != null && !keyDialoguePlayed)
            gameplayUI.SetActive(true);

        CameraZone[] zones = FindObjectsOfType<CameraZone>();
        foreach (CameraZone zone in zones)
            zone.enabled = true;

        if (minigameCamera != null)
            minigameCamera.gameObject.SetActive(false);

        if (outsideCamera != null)
            outsideCamera.gameObject.SetActive(true);

        StopAllCoroutines();
        pointCoroutines.Clear();

        foreach (GameObject bubble in activeBubbles)
        {
            if (bubble != null) Destroy(bubble);
        }
        activeBubbles.Clear();
    }

    IEnumerator WaitForDialogueThenRestoreUI()
    {
        yield return new WaitUntil(() => DialogueManager.Instance == null || !DialogueManager.Instance.IsDialogueActive());

        if (DialogueManager.Instance != null && DialogueManager.Instance.gameplayUI != null)
            DialogueManager.Instance.gameplayUI.SetActive(true);
    }

    public bool CanInteract()
    {
        return !keyCollected && (SaveManager.Instance != null && SaveManager.Instance.IsGuitarDelivered());
    }

    public bool IsInPuzzle()
    {
        return isInPuzzle;
    }
}