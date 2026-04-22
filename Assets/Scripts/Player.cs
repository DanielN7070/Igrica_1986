using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int coins;
    public int health = 100;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public Image healthImage;

    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator animator;

    public int exstraJumpsValue = 1;
    private int exstraJumps;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        exstraJumps = exstraJumpsValue;
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2 (moveInput * moveSpeed, rb.linearVelocity.y);

        if (isGrounded)
        {
            exstraJumps = exstraJumpsValue;
        }

        if (Input.GetKeyDown(KeyCode.Space))
    {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (exstraJumps > 0) {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                exstraJumps--;
            }

        }
        SetAnimation(moveInput);
        healthImage.fillAmount = health / 100f;

    }
    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    private void SetAnimation(float moveInput )
    {
        if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        } else if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }

        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("Player_Animation");
            }
            else {
                animator.Play("Player_Run");
            }
        }
        else
        {
              if (rb.linearVelocityY > 0)
            {
                animator.Play("Player_Jump");
            }
            else
            {
                animator.Play("Player_fall");
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Damage")
        {
            health -= 25;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            StartCoroutine(BlinkRed());

            if (health <= 0)
            {
                Die();
            }
        }
    }
    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red; 
        yield return new WaitForSeconds (0.1f);
        spriteRenderer.color = Color.white;
       

    }
    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
