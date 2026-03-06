using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public bool isPause;
    public LevelsDBSO levelsDB;
    public Action OnEndChangeScene;
    public bool gameStarted;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void OnHandleEndLoadData()
    {
        _ = FindNewLevels();
    }
    public async Awaitable FindNewLevels()
    {
        foreach (var level in levelsDB.levels)
        {
            if (!GameData.Instance.gameDataInfo.levels.ContainsKey(level.Key))
            {
                GameData.Instance.gameDataInfo.levels.Add(level.Key, new GameData.LevelInfo { isUnlock = false, bestTime = 0 });
            }
        }
        GameData.Instance.SaveGameData();
    }
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;
    }
    public async Awaitable UnloadScene(string sceneName)
    {
        if (Enum.TryParse(sceneName, out TypeScene typeScene))
        {
            switch(typeScene)
            {
                case TypeScene.OptionsScene:
                    await OptionsManager.Instance.CloseMenu();
                    await SceneManager.UnloadSceneAsync(sceneName);
                    isPause = false;
                    break;
                case TypeScene.CreditsScene:                    
                    break;
            }
        }
    }
    public async Awaitable LoadScene(string sceneName)
    {
        gameStarted = false;
        if (Enum.TryParse(sceneName, out TypeScene typeScene))
        {
            switch(typeScene)
            {
                case TypeScene.HomeScene:
                    _ = AudioManager.Instance.FadeOut();
                    await Loader.Instance.CloseLoader();
                    SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
                    _ = AudioManager.Instance.FadeIn();
                    await Loader.Instance.OpenLoader();
                    break;
                case TypeScene.OptionsScene:
                case TypeScene.CreditsScene:
                case TypeScene.WinScene:
                    SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
                    break;
                case TypeScene.Reload:
                    _ = AudioManager.Instance.FadeOut();
                    await Loader.Instance.CloseLoader();
                    await SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
                    _ = AudioManager.Instance.FadeIn();
                    await Loader.Instance.OpenLoader();
                    OnEndChangeScene?.Invoke();
                    gameStarted = true;
                    break;
                case TypeScene.Exit:
                    _ = AudioManager.Instance.FadeOut();
                    await Loader.Instance.CloseLoader();
                    Application.Quit();
                    break;
                case TypeScene.NextLevel:
                    int currentLevelIndex = int.Parse(SceneManager.GetActiveScene().name.Replace("level", ""));
                    string nextSceneName = "Level" + (currentLevelIndex + 1);
                    _ = AudioManager.Instance.FadeOut();
                    await Loader.Instance.CloseLoader();
                    await SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Single);
                    _ = AudioManager.Instance.FadeIn();
                    await Loader.Instance.OpenLoader();
                    OnEndChangeScene?.Invoke();
                    gameStarted = true;
                    break;
            }
        }
        else
        {
            _ = AudioManager.Instance.FadeOut();
            await Loader.Instance.CloseLoader();
            await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            _ = AudioManager.Instance.FadeIn();
            await Loader.Instance.OpenLoader();
            OnEndChangeScene?.Invoke();
            gameStarted = true;
        }
    }
    [NaughtyAttributes.Button]
    public void HandleStartGame()
    {
        OnEndChangeScene?.Invoke();
        gameStarted = true;
    }
    public enum TypeScene
    {
        HomeScene = 0,
        OptionsScene = 1,
        CreditsScene = 2,
        Reload = 3,
        Exit = 4,
        WinScene = 5,
        NextLevel = 6,
    }
}
