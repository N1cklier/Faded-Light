using UnityEngine;

public class OneTimeDialogueTrigger : MonoBehaviour
{
    [Header("Диалог")]
    public Dialogue dialogue;

    [Header("Уникальный ID для сохранения")]
    public string triggerID;

    private bool triggered = false;

    void Start()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.HasTriggered(triggerID))
        {
            triggered = true;
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (triggered) return;
        if (dialogue == null) return;

        triggered = true;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(dialogue, false);
        }

        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.AddTriggeredSound(triggerID);
            SaveManager.Instance.Save();
        }

        GetComponent<Collider2D>().enabled = false;
    }
}