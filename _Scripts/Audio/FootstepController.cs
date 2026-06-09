using UnityEngine;

public class FootstepController : MonoBehaviour
{
    [Header("Настройки")]
    public AudioClip[] footstepSounds;
    public float stepInterval = 0.8f;
    public float volume = 0.3f;

    [Header("Привязка")]
    public PlayerController player;
    public Animator animator;

    private float stepTimer = 0f;
    private bool isMoving = false;

    void Start()
    {
        if (player == null)
            player = GetComponent<PlayerController>();
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        isMoving = animator != null && animator.GetBool("IsWalking") && !player.isDead;

        if (isMoving)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    void PlayFootstep()
    {
        if (footstepSounds == null || footstepSounds.Length == 0) return;

        int index = Random.Range(0, footstepSounds.Length);
        AudioClip clip = footstepSounds[index];

        if (clip != null)
        {
            SoundPlayer.Instance.Play(clip, volume);
        }
    }
}