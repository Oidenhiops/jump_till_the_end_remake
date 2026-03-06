using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelsDB", menuName = "ScriptableObjects/DB/LevelsDB", order = 1)]
public class LevelsDBSO : ScriptableObject
{
    public SerializedDictionary<int, LevelInfo> levels;
    [Serializable]
    public class LevelInfo
    {
        public string levelName;
        public string sceneName;
        public SerializedDictionary<Stars, int> timeToUnlockStars;
    }
    public void GetMinTimeToUnlockStars(int levelIndex, float time, out List<Stars> stars)
    {
        stars = new List<Stars>();
        if (levels.TryGetValue(levelIndex, out LevelInfo levelInfo))
        {
            foreach (var timeToUnlockStar in levelInfo.timeToUnlockStars)
            {
                if (time <= timeToUnlockStar.Value)
                {
                    stars.Add(timeToUnlockStar.Key);
                }
            }
        }
    }
    public enum Stars
    {
        ThreeStars = 0,
        TwoStars = 1,
        OneStar = 2,
        ZeroStar = 3
    }
}