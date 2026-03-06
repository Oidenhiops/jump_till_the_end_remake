using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinSceneManager : MonoBehaviour
{
    public SerializedDictionary<LevelsDBSO.Stars, Image> starsImages = new SerializedDictionary<LevelsDBSO.Stars, Image>();
    public Animator animator;
    void Awake()
    {
        _ = FillStars();
    }
    async Awaitable FillStars()
    {
        int currentLevelIndex = int.Parse(SceneManager.GetActiveScene().name.Replace("level", ""));
        float elapsedTime = 0;
        float durarion = 0.5f;
        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            await Awaitable.NextFrameAsync();
        }
        GameManager.Instance.levelsDB.GetMinTimeToUnlockStars(currentLevelIndex, LevelManager.Instance.timer, out List<LevelsDBSO.Stars> stars);
        while (elapsedTime < durarion)
        {
            elapsedTime += Time.deltaTime;
            foreach (var star in stars)
            {
                if (starsImages.TryGetValue(star, out Image starImage))
                {
                    starImage.fillAmount = elapsedTime / durarion;
                }
            }
            await Awaitable.NextFrameAsync();
        }
    }
}