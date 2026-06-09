using UnityEngine;

public class ApathyBlob : MonoBehaviour
{
    [Header("Настройки прозрачности")]
    public float minAlpha = 0.1f;
    public float maxAlpha = 1f;
    public float dissolveSpeed = 0.5f;
    public float reappearSpeed = 0.2f;

    private SpriteRenderer spriteRenderer;
    private Collider2D col; 

    private float currentAlpha = 1f; 
    private bool isInLight = false;
    private bool canKill = true;

    private bool playerInside = false;
    private PlayerController currentPlayer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        currentAlpha = maxAlpha;
        spriteRenderer.color = new Color(1, 1, 1, currentAlpha);
        col.enabled = true;
    }

    void Update()
    {
        float targetAlpha = isInLight ? minAlpha : maxAlpha;
        float speed = isInLight ? dissolveSpeed : reappearSpeed;
        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, speed * Time.deltaTime);
        spriteRenderer.color = new Color(1, 1, 1, currentAlpha);

        bool oldCanKill = canKill;
        canKill = (currentAlpha > maxAlpha * 0.99f) && !isInLight;

        if (!oldCanKill && canKill && playerInside && currentPlayer != null)
        {
            TryKillPlayer();
        }
    }

    void TryKillPlayer()
    {
        if (currentPlayer != null && !currentPlayer.isDead && canKill)
        {
            currentPlayer.Die();
            canKill = false;
            playerInside = false;
        }
    }

    public void EnterLight()
    {
        isInLight = true;
    }

    public void ExitLight()
    {
        isInLight = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                playerInside = true;
                currentPlayer = player;

                if (!player.isInvincible && canKill && !player.isDead)
                {
                    player.Die();
                    canKill = false;
                    playerInside = false;
                }
            }
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("PlayerLight"))
        {
            EnterLight();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            currentPlayer = null;
        }

        if (other.CompareTag("PlayerLight"))
        {
            ExitLight();
        }
    }
}