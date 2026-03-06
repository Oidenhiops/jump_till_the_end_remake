using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour, IPointerClickHandler
{
    public GameObject lockLevel;
    public TMP_Text levelNameText;
    public bool isUnlock = false;
    public int levelId;
    public SerializedDictionary<LevelsDBSO.Stars, Image> starsImages = new SerializedDictionary<LevelsDBSO.Stars, Image>();
    public void SetLevelInfo(int levelId)
    {
        if (GameData.Instance.gameDataInfo.levels.TryGetValue(levelId, out GameData.LevelInfo levelInfo))
        {
            isUnlock = levelInfo.isUnlock;
            lockLevel.SetActive(!levelInfo.isUnlock);
            levelNameText.text = GameManager.Instance.levelsDB.levels[levelId].levelName;
            if (levelInfo.isUnlock)
            {
                foreach (var star in starsImages)
                {
                    star.Value.enabled = levelInfo.bestTime == 0 ? false : levelInfo.bestTime <= GameManager.Instance.levelsDB.levels[levelId].timeToUnlockStars[star.Key];
                }
            }
        }
        if (levelId == 0)
        {
            gameObject.AddComponent<ManagementLanguage>().typeLOCS = GameData.TypeLOCS.System;
            gameObject.GetComponent<ManagementLanguage>().dialogText = levelNameText;
            gameObject.GetComponent<ManagementLanguage>().id = "tutorial_level";
            gameObject.GetComponent<ManagementLanguage>().RefreshDialog();
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isUnlock)
        {
            _ = GameManager.Instance.LoadScene(GameManager.Instance.levelsDB.levels[levelId].sceneName);
        }
    }
}
