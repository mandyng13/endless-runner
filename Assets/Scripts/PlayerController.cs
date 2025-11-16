using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;
    public float jumpForce = 5f;
    public int maxJumps = 2;

    [Header("Health")]
    public float lives = 3f;
    public float invincibleDuration = 2f;
    public UIManager ui;

    [Header("Audio & Effects")]
    public AudioClip jumpSound;

    public Animator anim;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private int jumpCount = 0;
    private bool isInvincible = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        // smooth jumping
        rb.mass = 2f;
        rb.gravityScale = 1.8f;
        rb.linearDamping = 0.3f;

        ui.UpdateHearts(lives);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
    }

    void Update()
    {
        Jump();
    }

    void Jump()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;

            if (jumpSound != null)
            {
                audioSource.PlayOneShot(jumpSound);
            }

            if (anim != null)
            {
                anim.SetBool("isJumping", true);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
            if (anim != null) anim.SetBool("isJumping", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle") && !isInvincible)
        {
            TakeDamage(0.5f);
            StartCoroutine(InvincibilityCoroutine());
        }
        else if (collision.CompareTag("Water") && !isInvincible)
        {
            TakeDamage(1f);
            Respawn(collision.transform);
        }
    }

    void TakeDamage(float amount)
    {
        lives = Mathf.Max(lives - amount, 0f);
        ui.UpdateHearts(lives);

        if (lives <= 0f)
        {
            Debug.Log("Game Over");
            ui.ShowGameOver();
        }
    }

    public void Heal(float amount)
    {
        lives = Mathf.Min(lives + amount, 3f);
        ui.UpdateHearts(lives);
    }

    void Respawn(Transform waterBlock)
    {
        rb.linearVelocity = Vector2.zero;
        transform.position = new Vector3(waterBlock.position.x - 0.64f * 10f, waterBlock.position.y, transform.position.z);
        StartCoroutine(InvincibilityCoroutine());
    }

    private System.Collections.IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float elapsed = 0f;
        while (elapsed < invincibleDuration)
        {
            if (sr != null) sr.enabled = !sr.enabled;
            elapsed += 0.2f;
            yield return new WaitForSeconds(0.2f);
        }

        if (sr != null) sr.enabled = true;
        isInvincible = false;
    }
}