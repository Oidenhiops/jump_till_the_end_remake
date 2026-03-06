using AYellowpaper.SerializedCollections;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundsDB", menuName = "ScriptableObjects/DB/SoundsDB", order = 1)]
public class SoundsDBSO : ScriptableObject
{
    public SerializedDictionary<TypeSound, SerializedDictionary<string, AudioClip[]>> sounds;
    public enum TypeSound
    {
        BGM = 0,
        SFX = 1,
    }
}