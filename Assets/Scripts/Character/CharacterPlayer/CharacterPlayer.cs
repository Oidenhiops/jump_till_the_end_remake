using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CharacterPlayer : MonoBehaviour
{
    public static CharacterPlayer Instance { get; private set; }
    public Animator animator;
    public SpriteRenderer characterRender;
    public Rigidbody2D rb;
    PlayerInputs playerInputs;
    public Vector2 movementDirection;
    public bool _isGrounded = false;
    public bool isGrounded
    {
        get => _isGrounded;
        set
        {
            if (!_isGrounded && value)
            {
                jumpCount = 1;
            }
            _isGrounded = value;
        }
    }
    public Action OnPlayerDie;
    public float jumpForce;
    public int jumpCount;
    public float speed;
    public bool startMovement;
    public bool cancelMovement;
    public Vector2 boxSize;
    public Vector2 boxOffset;
    public Vector2 boxOffsetGrounded;
    public Vector2 boxSizeGrounded;
    public float distance;
    public bool obtainedGear;
    public Transform spawnPosition;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            spawnPosition.transform.SetParent(null);
        }
    }
    void OnEnable()
    {
        playerInputs = new PlayerInputs();
        playerInputs.Player.Enable();
        playerInputs.Player.TouchPosition.Enable();
        playerInputs.Player.ScreenPress.Enable();
        playerInputs.Player.ScreenPress.started += OnHandleTouchScreen;
        playerInputs.Player.ScreenPress.canceled += OnHandleTouchScreen;
        OnPlayerDie += OnHandlePlayerDie;
    }
    void OnDisable()
    {
        playerInputs.Player.ScreenPress.started -= OnHandleTouchScreen;
        playerInputs.Player.ScreenPress.canceled -= OnHandleTouchScreen;
        playerInputs.Disable();
    }
    void InitialData()
    {
        startMovement = true;
        movementDirection = Vector2.right;
    }
    void Update()
    {
        rb.linearVelocity = new Vector2(movementDirection.x * speed, rb.linearVelocity.y);
        ValidateGroundType();
        ChangeDirection();
        animator.SetBool("VelocityY", !isGrounded);
        animator.SetBool("VelocityX", Mathf.Abs(rb.linearVelocityX) > 0);
    }
    public void ValidateGroundType()
    {
        CheckCollisionGrounded(out RaycastHit2D collisionGrounded);
        isGrounded = !!collisionGrounded;
        if (!!collisionGrounded)
        {
            if (collisionGrounded.collider.CompareTag("Ground"))
            {
                collisionGrounded.collider.GetComponent<MapConfig>().OnHandlePlayerEnter(collisionGrounded, MapConfig.TypeDirection.Down);
            }
        }
    }
    public void ChangeDirection()
    {
        CheckCollisionLeft(out RaycastHit2D collisionLeft);
        CheckCollisionRight(out RaycastHit2D collisionRight);
        if (!!collisionRight && movementDirection.x > 0)
        {
            movementDirection.x = -1;
            characterRender.flipX = true;
        }
        else if (!!collisionLeft && movementDirection.x < 0)
        {
            movementDirection.x = 1;
            characterRender.flipX = false;
        }
    }
    public void CheckCollisionLeft(out RaycastHit2D collisionLeft)
    {
        RaycastHit2D hitLeft = Physics2D.BoxCast(transform.position + (Vector3)boxOffset, boxSize, 0f, Vector2.left, distance, LayerMask.GetMask("Ground"));
        collisionLeft = hitLeft;
    }
    public void CheckCollisionRight(out RaycastHit2D collisionRight)
    {
        RaycastHit2D hitRight = Physics2D.BoxCast(transform.position + (Vector3)boxOffset, boxSize, 0f, Vector2.right, distance, LayerMask.GetMask("Ground"));
        collisionRight = hitRight;
    }
    public void CheckCollisionGrounded(out RaycastHit2D collisionGrounded)
    {
        RaycastHit2D hitGround = Physics2D.BoxCast(transform.position + (Vector3)boxOffsetGrounded, boxSizeGrounded, 0f, Vector2.down, distance, LayerMask.GetMask("Ground"));
        collisionGrounded = hitGround;
    }
    void OnHandleTouchScreen(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.gameStarted && !LevelManager.Instance.finishGame)
        {
            if (context.started)
            {
                if (!startMovement)
                {
                    InitialData();
                    return;
                }
                animator.SetBool("ChargeJump", true);
            }
            else if (context.canceled)
            {
                if (!cancelMovement)
                {
                    cancelMovement = true;
                    return;
                }
                animator.SetBool("ChargeJump", false);
                if (jumpCount > 0) JumpToPosition();
            }
        }
    }
    void OnHandlePlayerDie()
    {
        rb.linearVelocity = Vector2.zero;
        startMovement = false;
        characterRender.flipX = false;
        movementDirection = Vector2.zero;
        transform.position = spawnPosition.position;
        cancelMovement = false;
    }
    void OnDrawGizmos()
    {
        DrawBoxCastGizmo(Vector2.right, Color.green, boxSize, boxOffset);
        DrawBoxCastGizmo(Vector2.left, Color.blue, boxSize, boxOffset);
        DrawBoxCastGizmo(Vector2.down, Color.red, boxSizeGrounded, boxOffsetGrounded);
    }

    void DrawBoxCastGizmo(Vector2 direction, Color color, Vector2 size, Vector2 offset)
    {
        Gizmos.color = color;
        Vector2 origin = (Vector2)transform.position + offset;
        Vector2 end = origin + direction.normalized * distance;
        Gizmos.DrawWireCube(end, size);
    }
    void JumpToPosition()
    {
        jumpCount--;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Gear") && !obtainedGear)
        {
            obtainedGear = true;
            Gear.Instance.gearSprite.SetActive(false);
            Gear.Instance.OnHandleObtainGear?.Invoke();
        }
        else if (collision.CompareTag("Portal") && obtainedGear)
        {
            LevelManager.Instance.OnHandleLevelFinished();
        }
        else if (collision.CompareTag("Enemy"))
        {
            LevelManager.Instance.OnHandlePlayerDied();
            OnPlayerDie?.Invoke();
        }
        else if (collision.CompareTag("Orb"))
        {
            collision.GetComponent<OrbBase>().OnPlayerEnter(this);
        }
    }
}
