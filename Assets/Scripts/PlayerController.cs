using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D body;
    public Animator animator;
    public float playerSpeed = 5;
    public float jumpHeight = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerMovementHandler();
    }

    bool facingRight = true;
    void playerMovementHandler()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpHeight);
        }

        if (Keyboard.current.dKey.isPressed && !facingRight)
        {
            body.linearVelocity = new Vector2(playerSpeed, body.linearVelocity.y);
            flip();
        }
        else if (Keyboard.current.aKey.isPressed && facingRight)
        {
            body.linearVelocity = new Vector2(-playerSpeed, body.linearVelocity.y);
            flip();
        }
    }

    void flip()
    {
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
