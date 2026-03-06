using System;
using System.Threading.Tasks;
using AYellowpaper.SerializedCollections;
using UnityEngine;
public class GameManagerHelper : MonoBehaviour
{
    public SerializedDictionary<string, bool> uniqueAudioInstances;
    [NonSerialized] public GameObject lastButtonSelected;
    public void ChangeScene(int typeScene)
    {
        GameManager.TypeScene scene = (GameManager.TypeScene)typeScene;
        _ = GameManager.Instance.LoadScene(scene.ToString());
    }
    public void ChangeScene(GameManager.TypeScene typeScene)
    {
        _ = GameManager.Instance.LoadScene(typeScene.ToString());
    }
    public void UnloadScene(int typeScene)
    {
        GameManager.TypeScene scene = (GameManager.TypeScene)typeScene;
        _ = GameManager.Instance.UnloadScene(scene.ToString());
    }
    public void UnloadScene(GameManager.TypeScene typeScene)
    {
        _ = GameManager.Instance.UnloadScene(typeScene.ToString());
    }
    public void SaveGameData()
    {
        GameData.Instance.SaveGameData();
    }
    public void SaveSystemData()
    {
        GameData.Instance.SaveSystemData();
    }
    #region PlayASounds
    public void PlayASound(string clipId)
    {
        _ = AudioManager.Instance.PlayASound(AudioManager.Instance.GetAudioClip(SoundsDBSO.TypeSound.SFX, clipId), false);
    }
    public void PlayASoundButton(string clipId)
    {
        _ = AudioManager.Instance.PlayASound(AudioManager.Instance.GetAudioClip(SoundsDBSO.TypeSound.SFX, clipId), false);
    }
    public async Awaitable PlayASoundButtonUniqueInstance(string clipId)
    {
        if (!uniqueAudioInstances.ContainsKey(clipId))
        {
            _ = AudioManager.Instance.PlayASound(AudioManager.Instance.GetAudioClip(SoundsDBSO.TypeSound.SFX, clipId), false);
            uniqueAudioInstances.Add(clipId, true);
            await Task.Delay(TimeSpan.FromSeconds(AudioManager.Instance.GetAudioClip(SoundsDBSO.TypeSound.SFX, clipId).length));
            uniqueAudioInstances.Remove(clipId);
        }
    }
    #endregion
    public void SetAudioMixerData()
    {
        AudioManager.Instance.SetAudioMixerData();
    }
}
