using UnityEngine;

public class ApathyBlobAnimation : MonoBehaviour
{
    [Header("Настройки анимации Bubble")]
    public float minTimeBetweenBubbles = 5f; 
    public float maxTimeBetweenBubbles = 10f; 

    private Animator animator;
    private float timer;
    private float nextBubbleTime;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            return;
        }

        SetRandomBubbleTime();
    }

    void Update()
    {
        if (animator == null) return;

        timer += Time.deltaTime;

        if (timer >= nextBubbleTime)
        {
            animator.SetTrigger("Bubble");

            timer = 0f;
            SetRandomBubbleTime();
        }
    }

    void SetRandomBubbleTime()
    {
        nextBubbleTime = Random.Range(minTimeBetweenBubbles, maxTimeBetweenBubbles);
    }
}