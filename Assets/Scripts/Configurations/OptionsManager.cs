using System;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public static OptionsManager Instance { get; private set; }
    public TMP_Dropdown dropdownLanguage;
    public SerializedDictionary<AudioManager.TypeSound, Slider> soundInfo;
    public GameObject buttonsInGame;
    public GameObject muteCheck;
    public GameManagerHelper gameManagerHelper;
    public Animator animator;
    public bool isMenuActive;
    void OnEnable()
    {
        _ = EnableMenu();
    }
    async Awaitable EnableMenu()
    {
        Instance = this;
        GameManager.Instance.isPause = true;
        InitializeLanguageDropdown();
        SetVolumeSliders();
        muteCheck.SetActive(GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.isMute);
        if (SceneManager.GetSceneByName("HomeScene").isLoaded) buttonsInGame.SetActive(false);
        await Awaitable.NextFrameAsync();
        isMenuActive = true;
        Time.timeScale = 0;
    }
    void OnDisable()
    {
        Time.timeScale = 1;
    }
    void OnDestroy()
    {
        Time.timeScale = 1;        
    }
    public void InitializeLanguageDropdown()
    {
        dropdownLanguage.options.Clear();
        foreach (GameData.TypeLanguage language in Enum.GetValues(typeof(GameData.TypeLanguage)))
        {
            TMP_Dropdown.OptionData option = new TMP_Dropdown.OptionData
            {
                text = language.ToString()
            };
            dropdownLanguage.options.Add(option);
        }
        for (int i = 0; i < dropdownLanguage.options.Count; i++)
        {
            if (dropdownLanguage.options[i].text == GameData.Instance.systemDataInfo.configurationsInfo.currentLanguage.ToString())
            {
                dropdownLanguage.value = i;
                break;
            }
        }
    }
    public void ChangeLanguage()
    {
        GameData.TypeLanguage language = (GameData.TypeLanguage)dropdownLanguage.value;
        GameData.Instance.ChangeLanguage(language);
        GameData.Instance.SaveSystemData();
    }
    public void SetVolumeSliders()
    {
        soundInfo[AudioManager.TypeSound.BGM].value = GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.BGMalue;
        soundInfo[AudioManager.TypeSound.SFX].value = GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.SFXalue;
    }
    public void SetSoundValue(Slider slider)
    {
        if (isMenuActive)
        {
            foreach (var item in soundInfo)
            {
                if (item.Value == slider)
                {
                    switch (item.Key)
                    {
                        case AudioManager.TypeSound.BGM:
                            GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.BGMalue = slider.value;
                            break;
                        case AudioManager.TypeSound.SFX:
                            GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.SFXalue = slider.value;
                            break;
                    }
                    break;
                }
            }
            _ = gameManagerHelper.PlayASoundButtonUniqueInstance("SliderButton");
            SetVolumeSliders();
            AudioManager.Instance.SetAudioMixerData();
        }
    }
    public void SetMute()
    {
        GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.isMute = !GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.isMute;
        muteCheck.SetActive(GameData.Instance.systemDataInfo.configurationsInfo.soundConfiguration.isMute);
        AudioManager.Instance.SetAudioMixerData();
    }
    public async Awaitable CloseMenu()
    {
        animator.Play("Close", 0, 0f);
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Close"))
        {
            await Awaitable.NextFrameAsync();
        }
        while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1)
        {
            await Awaitable.NextFrameAsync();
        }
    }
}