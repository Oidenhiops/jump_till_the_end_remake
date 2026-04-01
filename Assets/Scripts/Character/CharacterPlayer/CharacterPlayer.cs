using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CharacterPlayer : MonoBehaviour
{
    public static CharacterPlayer Instance { get; private set; }
    public Animator animator;
    public SpriteRenderer characterRender;
    public Rigidbody2D rb;
    public Image powerBarFill;
    PlayerInputs playerInputs;
    public Vector2 movementDirection;
    public float jumpForce;
    bool startJump;
    public float maxJumpForce = 10f;
    public float speed;
    public float appliedSpeed;
    public bool startMovement;
    public float timeToMaxJumpForce = 2f;
    public Vector2 boxSize;
    public Vector2 boxOffset;
    public float distance;
    public bool obtainedGear;
    public float bounceForce = 10f;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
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
    }
    void OnDisable()
    {
        playerInputs.Player.ScreenPress.started -= OnHandleTouchScreen;
        playerInputs.Player.ScreenPress.canceled -= OnHandleTouchScreen;
        playerInputs.Disable();
    }
    void Update()
    {
        rb.linearVelocity = new Vector2(movementDirection.x * speed, rb.linearVelocity.y);
        ChangeDirection();
        animator.SetBool("VelocityY", Mathf.Abs(rb.linearVelocityY) > 0);
        animator.SetBool("VelocityX", Mathf.Abs(rb.linearVelocityX) > 0);
    }
    public void ChangeDirection()
    {
        CheckWalls(out bool hasWallRight, out bool hasWallLeft);
        if (hasWallRight && movementDirection.x > 0)
        {
            movementDirection.x = -1;
            characterRender.flipX = true;
        }
        else if (hasWallLeft && movementDirection.x < 0)
        {
            movementDirection.x = 1;
            characterRender.flipX = false;
        }
    }
    void OnHandleTouchScreen(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.gameStarted && !LevelManager.Instance.finishGame)
        {
            if (context.started)
            {
                if (!startMovement)
                {
                    startMovement = true;
                    movementDirection = Vector2.right;
                }
                startJump = true;
                _ = ToggleJumpForce();
                powerBarFill.transform.parent.gameObject.SetActive(true);
                animator.SetBool("ChargeJump", true);
            }
            else if (context.canceled)
            {
                startJump = false;
                powerBarFill.transform.parent.gameObject.SetActive(false);
                animator.SetBool("ChargeJump", false);
                if (!animator.GetBool("VelocityY")) JumpToPosition();
            }
        }
    }
    public void CheckWalls(out bool hasWallRight, out bool hasWallLeft)
    {
        RaycastHit2D hitRight = Physics2D.BoxCast(transform.position + (Vector3)boxOffset, boxSize, 0f, Vector2.right, distance, LayerMask.GetMask("Ground"));
        RaycastHit2D hitLeft = Physics2D.BoxCast(transform.position + (Vector3)boxOffset, boxSize, 0f, Vector2.left, distance, LayerMask.GetMask("Ground"));
        hasWallRight = hitRight.collider != null;
        hasWallLeft = hitLeft.collider != null;
    }
    void OnDrawGizmos()
{
    DrawBoxCastGizmo(Vector2.right, Color.green);
    DrawBoxCastGizmo(Vector2.left, Color.blue);
}

void DrawBoxCastGizmo(Vector2 direction, Color color)
{
    Gizmos.color = color;

    Vector2 origin = (Vector2)transform.position + boxOffset;
    Vector2 end = origin + direction.normalized * distance;

    // 🔹 Caja inicial
    Gizmos.DrawWireCube(origin, boxSize);

    // 🔹 Caja final (hasta donde llega el cast)
    Gizmos.DrawWireCube(end, boxSize);

    // 🔹 Línea de recorrido
    Gizmos.DrawLine(origin, end);

    // 🔹 Bordes (para ver mejor el volumen)
    Vector2 halfSize = boxSize / 2f;

    Vector2 topLeftStart = origin + new Vector2(-halfSize.x, halfSize.y);
    Vector2 topRightStart = origin + new Vector2(halfSize.x, halfSize.y);
    Vector2 bottomLeftStart = origin + new Vector2(-halfSize.x, -halfSize.y);
    Vector2 bottomRightStart = origin + new Vector2(halfSize.x, -halfSize.y);

    Vector2 topLeftEnd = end + new Vector2(-halfSize.x, halfSize.y);
    Vector2 topRightEnd = end + new Vector2(halfSize.x, halfSize.y);
    Vector2 bottomLeftEnd = end + new Vector2(-halfSize.x, -halfSize.y);
    Vector2 bottomRightEnd = end + new Vector2(halfSize.x, -halfSize.y);

    Gizmos.DrawLine(topLeftStart, topLeftEnd);
    Gizmos.DrawLine(topRightStart, topRightEnd);
    Gizmos.DrawLine(bottomLeftStart, bottomLeftEnd);
    Gizmos.DrawLine(bottomRightStart, bottomRightEnd);
}
    void JumpToPosition()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }
    async Awaitable ToggleJumpForce()
    {
        jumpForce = 0;
        float elapsedTime = 0f;
        float duration = timeToMaxJumpForce;
        bool isIncreasing = true;
        while (startJump)
        {
            elapsedTime += Time.deltaTime;
            if (isIncreasing)
            {
                jumpForce = Mathf.Lerp(0, maxJumpForce, elapsedTime / duration);
            }
            else
            {
                jumpForce = Mathf.Lerp(maxJumpForce, 0, elapsedTime / duration);
            }
            if (elapsedTime >= duration)
            {
                elapsedTime = 0f;
                isIncreasing = !isIncreasing;
            }
            powerBarFill.fillAmount = jumpForce / maxJumpForce;
            await Awaitable.NextFrameAsync();
        }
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
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground") && startMovement)
        {
            Vector2Int bounceDirection;
            if (Mathf.Abs(collision.contacts[0].normal.x) > Mathf.Abs(collision.contacts[0].normal.y))
            {
                bounceDirection = new Vector2Int(collision.contacts[0].normal.x > 0 ? -1 : 1, 0);
            }
            else
            {
                bounceDirection = new Vector2Int(0, collision.contacts[0].normal.y > 0 ? -1 : 1);
            }
            collision.collider.GetComponent<MapConfig>().OnHandlePlayerEnter(collision, bounceDirection);
        }
    }
}
