using System;
using TMPro;
using UnityEngine;

public class ManagementLanguage : MonoBehaviour
{
    public GameData.TypeLOCS typeLOCS;
    public TMP_Text dialogText;
    public string id = "";
    void OnEnable()
    {
        GameData.Instance.systemDataInfo.configurationsInfo.OnLanguageChange += RefreshDialog;
    }
    void OnDisable()
    {
        GameData.Instance.systemDataInfo.configurationsInfo.OnLanguageChange -= RefreshDialog;
    }
    void Awake()
    {
        if (dialogText) RefreshDialog();
    }
    public void RefreshDialog(GameData.TypeLanguage language = GameData.TypeLanguage.English)
    {
        dialogText.text = GameData.Instance.GetDialog(id, typeLOCS).dialog;
    }
}