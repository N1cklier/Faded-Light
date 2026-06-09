using UnityEngine;
using System.Collections.Generic;

public class FlashlightBeam : MonoBehaviour
{
    private List<ApathyBlob> blobsInBeam = new List<ApathyBlob>();
    private Collider2D beamCollider;

    void Start()
    {
        beamCollider = GetComponent<Collider2D>();
    }

    void OnEnable()
    {
        CheckForExistingBlobs();
    }

    void OnDisable()
    {
        foreach (ApathyBlob blob in blobsInBeam)
        {
            if (blob != null)
            {
                blob.ExitLight();
            }
        }
        blobsInBeam.Clear();
    }

    void CheckForExistingBlobs()
    {
        if (beamCollider == null) return;

        List<Collider2D> resultsList = new List<Collider2D>();
        ContactFilter2D filter = new ContactFilter2D(); 
        filter.useTriggers = true;

        beamCollider.OverlapCollider(filter, resultsList);

        foreach (Collider2D col in resultsList)
        {
            if (col.CompareTag("ApathyBlob"))
            {
                ApathyBlob blob = col.GetComponent<ApathyBlob>();
                if (blob != null && !blobsInBeam.Contains(blob))
                {
                    blobsInBeam.Add(blob);
                    blob.EnterLight();
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ApathyBlob"))
        {
            ApathyBlob blob = other.GetComponent<ApathyBlob>();
            if (blob != null && !blobsInBeam.Contains(blob))
            {
                blobsInBeam.Add(blob);
                blob.EnterLight();
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("ApathyBlob"))
        {
            ApathyBlob blob = other.GetComponent<ApathyBlob>();
            if (blob != null && blobsInBeam.Contains(blob))
            {
                blobsInBeam.Remove(blob);
                blob.ExitLight();
            }
        }
    }

    void Update()
    {
        for (int i = blobsInBeam.Count - 1; i >= 0; i--)
        {
            if (blobsInBeam[i] == null)
            {
                blobsInBeam.RemoveAt(i);
            }
        }
    }
}