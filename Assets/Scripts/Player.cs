using System.Collections;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float jumpForce = 15f;
    private Rigidbody2D rb;
    private bool isGrounded;
    [SerializeField]
    private Transform groundCheck;
    [SerializeField]
    private float groundCheckRadius = 0.2f;
    [SerializeField]
    private LayerMask groundLayer;
    private Animator anim;
    [SerializeField]
    private BoxCollider2D normalCollider;
    [SerializeField]
    private CapsuleCollider2D duckCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        normalCollider.enabled = true;
        duckCollider.enabled = false;


    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = CheckIfGrounded();
        HandleJump();
        HandleDuck();
        HandleSoundEffect();
    }
    public void Fly()
    {
        transform.position = new Vector2(0, 2);
        rb.gravityScale = 0;
    }

    public void Landing()
    {
        rb.gravityScale = 5;
    }

    public void JumpPowerUp(float jump)
    {
        jumpForce = jump;
    }
    public float getJumpForce()
    {
        return jumpForce;
    }

    private bool CheckIfGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            anim.SetBool("isJump", true);
            rb.linearVelocity = Vector2.up * jumpForce;
        }
        else if (isGrounded)
        {
            anim.SetBool("isJump", false);
        }
    }

    private void HandleDuck()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            normalCollider.enabled = false;
            duckCollider.enabled = true;
            anim.SetBool("isDuck", true);
        }
        else if (Input.GetKeyUp(KeyCode.DownArrow))
        {
            normalCollider.enabled = true;
            duckCollider.enabled = false;
            anim.SetBool("isDuck", false);
        }
    }

    public void HandleSoundEffect()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            AudioManager.instance.PlayJumpClip();
        }

        if (isGrounded && !AudioManager.instance.HasPlayEffectSound())
        {
            AudioManager.instance.PlayTapClip();
            AudioManager.instance.SetHasPlayEffectSound(true);
        }

        if (!isGrounded)
        {
            AudioManager.instance.SetHasPlayEffectSound(false);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            AudioManager.instance.PlayDuckClip();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            AudioManager.instance.PlayHurtClip();
        }
        else if (collision.CompareTag("PowerUp"))
        {
            AudioManager.instance.PlayItemPickUp();
        }
    }

}
