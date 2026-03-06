using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CharacterPlayer : MonoBehaviour
{
    public static CharacterPlayer Instance { get; private set; }
    public Animator animator;
    public SpriteRenderer characterRender;
    public Rigidbody2D rb;
    public RectTransform rotationToLaunch;
    public Image powerBarFill;
    PlayerInputs playerInputs;
    public float jumpForce;
    bool startJump;
    Vector2 initialPos;
    Vector2 finalPos;
    public float maxJumpForce = 10f;
    public float timeToMaxJumpForce = 2f;
    public Vector2 boxSize;
    public Vector2 boxOffset;
    public bool obtainedGear;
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
        playerInputs.Player.TouchPosition.performed += OnHandleMoveTouch;
    }
    void OnDisable()
    {
        playerInputs.Player.ScreenPress.started -= OnHandleTouchScreen;
        playerInputs.Player.ScreenPress.canceled -= OnHandleTouchScreen;
        playerInputs.Player.TouchPosition.performed -= OnHandleMoveTouch;
        playerInputs.Disable();
    }
    void Update()
    {
        animator.SetBool("VelocityY", Mathf.Abs(rb.linearVelocityY) > 0);
        animator.SetBool("VelocityX", Mathf.Abs(rb.linearVelocityX) > 0);
    }
    void FixedUpdate()
    {
        animator.SetBool("IsGrounded", Physics2D.BoxCast(transform.position + (Vector3)boxOffset, boxSize, 0f, Vector2.down, 0.1f, LayerMask.GetMask("Ground")));
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Vector3 origin = transform.position + (Vector3)boxOffset;
        Vector3 castPosition = origin + Vector3.down * 0.1f;

        Gizmos.DrawWireCube(castPosition, boxSize);
    }
    void OnHandleTouchScreen(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.gameStarted && !LevelManager.Instance.finishGame)
        {
            if (context.started)
            {
                startJump = true;
                _ = ToggleJumpForce();
                rotationToLaunch.gameObject.SetActive(true);
                powerBarFill.transform.parent.gameObject.SetActive(true);
                animator.SetBool("ChargeJump", true);
                initialPos = Camera.main.ScreenToWorldPoint(playerInputs.Player.TouchPosition.ReadValue<Vector2>());
                finalPos = initialPos + Vector2.up;
                RotateToLaunch();
            }
            else if (context.canceled)
            {
                startJump = false;
                rotationToLaunch.gameObject.SetActive(false);
                powerBarFill.transform.parent.gameObject.SetActive(false);
                animator.SetBool("ChargeJump", false);
                if (!animator.GetBool("VelocityY")) JumpToPosition();
            }
        }
    }
    void OnHandleMoveTouch(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.gameStarted && !LevelManager.Instance.finishGame)
        {
            finalPos = Camera.main.ScreenToWorldPoint(context.ReadValue<Vector2>());
            ChangeCharacterRenderDirection();
            RotateToLaunch();
        }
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
    void JumpToPosition()
    {
        Vector2 direction = finalPos - initialPos;
        direction.Normalize();
        rb.AddForce(direction * jumpForce, ForceMode2D.Impulse);
    }
    void ChangeCharacterRenderDirection()
    {
        characterRender.flipX = finalPos.x < initialPos.x;
    }
    void RotateToLaunch()
    {
        Vector2 direction = finalPos - initialPos;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rotationToLaunch.rotation = Quaternion.Euler(0, 0, angle);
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
}
