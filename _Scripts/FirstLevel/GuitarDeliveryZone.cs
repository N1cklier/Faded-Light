using UnityEngine;
using System.Collections;

public class GuitarDeliveryZone : MonoBehaviour
{
    public Dialogue deliveryDialogue;
    private bool deliveryProcessed = false;
    private Collider2D zoneCollider;

    void Start()
    {
        zoneCollider = GetComponent<Collider2D>();
        if (zoneCollider != null)
        {
            zoneCollider.enabled = false;
            StartCoroutine(EnableZoneAfterDelay());
        }
    }

    private IEnumerator EnableZoneAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        if (zoneCollider != null)
            zoneCollider.enabled = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (deliveryProcessed) return;

        if (SaveManager.Instance != null && SaveManager.Instance.IsGuitarCollected() && !SaveManager.Instance.IsGuitarDelivered())
        {
            deliveryProcessed = true;
            InventoryManager.Instance.RemoveItem("Guitar");

            if (GuitarHumSound.Instance != null)
                GuitarHumSound.Instance.StopImmediate();

            if (deliveryDialogue != null)
            {
                DialogueManager.Instance.StartDialogue(deliveryDialogue, true);
            }

            SaveManager.Instance.SetGuitarDelivered(true);
            VolumeController.Instance.ApplyGuitarEffect();
            SaveManager.Instance.SetGuitarCollected(false);

            if (GuitarLightFollower.Instance != null)
                GuitarLightFollower.Instance.UpdateLightState();

            ApathyMonster monster = FindObjectOfType<ApathyMonster>();
            if (monster != null)
            {
                monster.SetGuitarMode(false);
            }

            ObjectActivatorOnEvent[] activators = FindObjectsOfType<ObjectActivatorOnEvent>();
            foreach (var activator in activators)
            {
                activator.ForceUpdate();
            }

            GameObject guitarObject = GameObject.Find("Guitar");
            if (guitarObject != null)
            {
                guitarObject.SetActive(false);
            }

            SaveManager.Instance.Save();
        }
    }

    public void ResetDeliveryProcessed()
    {
        deliveryProcessed = false;
    }
}