using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public float timer;
    public PlayerInputs playerInputs;
    public bool gameStarted;
    public bool startTimer;
    public bool finishGame;
    public TMP_Text timerText;
    public GameManagerHelper gameManagerHelper;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            playerInputs = new PlayerInputs();
            playerInputs.Enable();
            playerInputs.Player.ScreenPress.performed += OnHandleTouch;
            GameManager.Instance.OnEndChangeScene += OnHandleEndChangeScene;
        }
    }
    void OnDisable()
    {
        playerInputs.Player.ScreenPress.performed -= OnHandleTouch;
        GameManager.Instance.OnEndChangeScene -= OnHandleEndChangeScene;
        playerInputs.Disable();
    }
    private void OnHandleEndChangeScene()
    {
        gameStarted = true;
    }

    void OnHandleTouch(InputAction.CallbackContext context)
    {
        if (gameStarted && !startTimer)
        {
            startTimer = true;
            _ = HandleTimer();
        }
    }
    async Awaitable HandleTimer()
    {
        while (!finishGame)
        {
            timer += Time.deltaTime;
            timerText.text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(timer / 60f), Mathf.FloorToInt(timer % 60f));
            await Awaitable.NextFrameAsync();
        }
    }
    public void OnHandlePlayerDied()
    {
        CharacterPlayer.Instance.obtainedGear = false;
        Gear.Instance.OnHandleLoseGear?.Invoke();
        Gear.Instance.gearSprite.SetActive(true);
    }
    public void OnHandleLevelFinished()
    {
        finishGame = true;
        CharacterPlayer.Instance.rb.linearVelocity = Vector2.zero;
        CharacterPlayer.Instance.rb.constraints = RigidbodyConstraints2D.FreezeAll;
        _ = GameManager.Instance.LoadScene(GameManager.TypeScene.WinScene.ToString());
    }
}