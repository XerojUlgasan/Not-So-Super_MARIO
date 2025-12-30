using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D body;
    public SpriteRenderer render;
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

    void playerMovementHandler()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) // JUMP
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, jumpHeight);
        }

        if (Keyboard.current.dKey.isPressed) // LEFT, RIGHT
        {
            body.linearVelocity = new Vector2(playerSpeed, body.linearVelocity.y);
        }
        else if (Keyboard.current.aKey.isPressed)
        {
            body.linearVelocity = new Vector2(-playerSpeed, body.linearVelocity.y);
        }

        spriteAnimationHandler();
    }

    void spriteAnimationHandler()
    {

    }
}
