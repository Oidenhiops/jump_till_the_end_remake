using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;
using AYellowpaper.SerializedCollections;

public class GameData : MonoBehaviour
{
    public static GameData Instance { get; private set; }
    public GameDataInfo gameDataInfo = new GameDataInfo();
    public SystemDataInfo systemDataInfo = new SystemDataInfo();
    public Dictionary<TypeLOCS, Dictionary<TypeLanguage,Dictionary<string, DialogData>>> locs = new Dictionary<TypeLOCS, Dictionary<TypeLanguage,Dictionary<string, DialogData>>>();
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            _ = LoadData();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public async Awaitable LoadData()
    {
        try
        {
            await CheckFileExistance();
            LoadGameDataInfo();
            LoadSystemDataInfo();
            LoadLOCS();
            await Awaitable.NextFrameAsync();
            GameManager.Instance.OnHandleEndLoadData();
            AudioManager.Instance.OnHandleEndLoadData();
        }
        catch (Exception e)
        {
            Debug.LogError(e);
        }
    }
    public void LoadGameDataInfo()
    {
        ReadGameDataFromJson();
    }
    public void LoadSystemDataInfo()
    {
        systemDataInfo = ReadSystemDataFromJson();
    }
    public void SaveGameData()
    {
        WriteGameDataToJson();
    }
    public void SaveSystemData()
    {
        WriteSystemDataToJson();
    }
    void SetStartingGameData(ref GameDataInfo dataInfo)
    {
        foreach (var level in GameManager.Instance.levelsDB.levels)
        {
            dataInfo.levels.Add(level.Key, new LevelInfo { isUnlock = level.Key == 0, bestTime = 0, isCompleted = false });
        }
    }
    async Awaitable SetStartingData()
    {
        GameDataInfo gameData = new GameDataInfo
        {
            createdDate = DateTime.Now.ToString("dd/MM/yyyy"),
            levels = new SerializedDictionary<int, LevelInfo>()
        };

        SystemDataInfo systemData = new SystemDataInfo();
        systemDataInfo.configurationsInfo.currentLanguage = TypeLanguage.English;
        SetStartingSoundData(ref systemData);
        SetStartingGameData(ref gameData);
        gameDataInfo = gameData;
        systemDataInfo = systemData;
        SaveGameData();
    }
    void SetStartingSoundData(ref SystemDataInfo dataInfo)
    {
        dataInfo.configurationsInfo.soundConfiguration.MASTERValue = 25;
        dataInfo.configurationsInfo.soundConfiguration.BGMalue = 25;
        dataInfo.configurationsInfo.soundConfiguration.SFXalue = 25;
    }
    public void ChangeLanguage(TypeLanguage language)
    {
        systemDataInfo.configurationsInfo.currentLanguage = language;
        SaveSystemData();
    }
    async Awaitable CheckFileExistance()
    {
        if (!File.Exists(DataPath(TypeSaveData.SystemDataInfo)))
        {
            File.Create(DataPath(TypeSaveData.SystemDataInfo)).Close();
            await SetStartingData();
            string gameDataString = JsonUtility.ToJson(gameDataInfo);
            string systemDataString = JsonUtility.ToJson(systemDataInfo);
            File.WriteAllText(DataPath(TypeSaveData.SystemDataInfo), gameDataString);
            File.WriteAllText(DataPath(TypeSaveData.SystemDataInfo), systemDataString);
        }
    }
    #region DialogsInfo
    void LoadLOCS()
    {
        try
        {
            TextAsset locsSystemEn = Resources.Load<TextAsset>("LOCS/En/LOC_System");
            TextAsset locsSystemEs = Resources.Load<TextAsset>("LOCS/Es/LOC_System");
            locs.Add(TypeLOCS.System, new Dictionary<TypeLanguage, Dictionary<string, DialogData>> {
                { TypeLanguage.English, TransformCSV(locsSystemEn) },
                { TypeLanguage.Español, TransformCSV(locsSystemEs) }
            });
        }
        catch
        {
            Debug.LogError("No se encontro el archivo LOC_System");
        }
    }
    Dictionary<string, DialogData> TransformCSV(TextAsset textAsset)
    {
        string[] lines = textAsset.text.Split('\n');
        List<string[]> textData = new List<string[]>();
        foreach (string line in lines)
        {
            string[] columns = line.Split(';');
            textData.Add(columns);
        }
        Dictionary<string, DialogData> data = new Dictionary<string, DialogData>();
        foreach (string[] text in textData)
        {
            data.Add(text[0], new DialogData { dialog = text[1], description = text[2] });
        }
        return data;
    }
    public DialogData GetDialog(string id, TypeLOCS typeLOCS)
    {
        if (locs[typeLOCS][systemDataInfo.configurationsInfo.currentLanguage].TryGetValue(id, out DialogData dialogs))
        {
            return dialogs;
        }
        Debug.LogError("No se encontro el dialogo con id: " + id);
        return new DialogData { description = "", dialog = "" };
    }
    #endregion
    #region ReadDataFromJson
    GameDataInfo ReadGameDataFromJson()
    {
        string dataString;
        string jsonFilePath = DataPath(TypeSaveData.GameDataInfo);
        dataString = File.ReadAllText(jsonFilePath);
        gameDataInfo = JsonUtility.FromJson<GameDataInfo>(dataString);
        return gameDataInfo;
    }
    SystemDataInfo ReadSystemDataFromJson()
    {
        string dataString;
        string jsonFilePath = DataPath(TypeSaveData.SystemDataInfo);
        dataString = File.ReadAllText(jsonFilePath);
        systemDataInfo = JsonUtility.FromJson<SystemDataInfo>(dataString);
        return systemDataInfo;
    }
    #endregion
    #region WriteDataToJson
    public void WriteGameDataToJson()
    {
        string jsonFilePath = DataPath(TypeSaveData.GameDataInfo);
        string dataString = JsonUtility.ToJson(gameDataInfo);
        File.WriteAllText(jsonFilePath, dataString);
    }
    public void WriteSystemDataToJson()
    {
        string jsonFilePath = DataPath(TypeSaveData.SystemDataInfo);
        string dataString = JsonUtility.ToJson(systemDataInfo);
        File.WriteAllText(jsonFilePath, dataString);
    }
    #endregion
    string DataPath(TypeSaveData typeSaveData)
    {
        return Path.Combine(Application.persistentDataPath, typeSaveData + ".json");
    }
    [Serializable]
    public class GameDataInfo
    {
        public string createdDate = "";
        public SerializedDictionary<int, LevelInfo> levels = new SerializedDictionary<int, LevelInfo>();
    }
    [Serializable]
    public class LevelInfo
    {
        public bool isUnlock = false;
        public bool isCompleted = false;
        public float bestTime = 0;
    }
    [Serializable]
    public class ConfigurationsInfo
    {
        public TypeLanguage _currentLanguage;
        public Action<TypeLanguage> OnLanguageChange;
        public TypeLanguage currentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    OnLanguageChange?.Invoke(_currentLanguage);
                }
            }
        }
        public SoundConfiguration soundConfiguration = new SoundConfiguration();
    }
    [Serializable]
    public class SoundConfiguration
    {
        public bool isMute = false;
        public float MASTERValue;
        public float BGMalue;
        public float SFXalue;
    }
    [Serializable]
    public class ResolutionConfiguration
    {
        public bool isFullScreen = false;
        public ResolutionsInfo currentResolution;
    }
    [Serializable]
    public class ResolutionsInfo
    {
        public int width = 0;
        public int height = 0;
        public ResolutionsInfo(int width, int height)
        {
            this.width = width;
            this.height = height;
        }
    }
    [Serializable]
    public class SystemDataInfo
    {
        public ConfigurationsInfo configurationsInfo = new ConfigurationsInfo();
    }
    public class DialogData
    {
        public string description;
        public string dialog;
    }
    public enum TypeLanguage
    {
        English = 0,
        Español = 1,
    }
    public enum TypeLOCS
    {
        None = 0,
        System = 1,
        Dialogs = 2,
        Items = 3,
        Skills = 4,
        Chars = 5
    }
    public enum TypeSaveData
    {
        None = 0,
        GameDataInfo = 1,
        SystemDataInfo = 2
    }
}