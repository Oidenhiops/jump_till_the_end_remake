using UnityEngine;
using UnityEngine.UI;

public class LevelSelector : MonoBehaviour
{
    public Transform container;
    public GameObject levelButtonPrefab;
    public GameObject levelsContainerPrefab;
    public ScrollRect scrollRect;
    void OnEnable()
    {
        LoadAllLevels(0);
    }
    void OnDisable()
    {
        foreach (Transform level in container.transform)
        {
            Destroy(level.gameObject);
        }            
    }
    void LoadAllLevels(int levelIndex)
    {
        GameObject levelsContainer = Instantiate(levelsContainerPrefab, container);
        for (int i = 0; i < 6; i++)
        {
            if (GameData.Instance.gameDataInfo.levels.ContainsKey(levelIndex))
            {
                LevelButton levelButton = Instantiate(levelButtonPrefab, levelsContainer.transform).GetComponent<LevelButton>();
                levelButton.SetLevelInfo(levelIndex);
            }
            if (i == 5)
            {
                if (GameData.Instance.gameDataInfo.levels.ContainsKey(levelIndex + 1))
                {
                    LoadAllLevels(levelIndex + 1);
                }
                else
                {
                    RectTransform rt = container.GetComponent<RectTransform>();
                    Vector2 pos = rt.anchoredPosition;
                    pos.x = 600f;
                    rt.anchoredPosition = pos;
                    break;
                }
            }
            levelIndex++;
        }
    }
}
