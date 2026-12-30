using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SliderValueText : MonoBehaviour
{
    TMP_Text valueText;
    private enum SettingType { Master, Music, SoundEffect, Sensitivity, Ambiant}
    [SerializeField] private SettingType settingType;
    string valueTextString;
    [SerializeField] Slider sliderValue;
    [SerializeField] bool DebugMode = false;
    float sliderValueF;

    void Awake()
    {
        if (valueText == null) valueText = GetComponentInChildren<TMP_Text>();
    }
    //Pour sensibilité valeur 0.1 par défaut

    private void OnEnable()
    {
        if (settingType == SettingType.Sensitivity)
        {

            if(DebugMode)
                Debug.Log("Sensi brute: " + PlayerController.lookSensitivity);
            sliderValueF = PlayerController.lookSensitivity*250;
            if (DebugMode)
                Debug.Log("Sensi modifiée: " + sliderValueF);

        }
        if (settingType == SettingType.SoundEffect)
        {
            if (DebugMode)
                Debug.Log("SFX volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetSFXVolume();
            if (DebugMode)
                Debug.Log("SFX volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Master)
        {
            if (DebugMode)
                Debug.Log("Master volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetMasterVolume();
            if (DebugMode)
                Debug.Log("Master volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Music)
        {
            if (DebugMode)
                Debug.Log("Music volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetMusicsVolume();
            if (DebugMode)
                Debug.Log("Music volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Ambiant)
        {
            if (DebugMode)
                Debug.Log("Ambience volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetAmbienceVolume();
            if (DebugMode)
                Debug.Log("Ambience volume modifié: " + sliderValueF);
        }
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;
        sliderValue.SetValueWithoutNotify(sliderValueF);
    }

    public void UpdateValue()
    {
        if (DebugMode)
            Debug.Log($"UpdateValue appelé : {settingType}");
        if (DebugMode)
            Debug.Log($"SoundsManager instance : {SoundsManagerScript.instance}");

        sliderValueF = sliderValue.value;
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;

        if (settingType == SettingType.Sensitivity)
        {
            PlayerController.lookSensitivity = sliderValueF / 250;
            if (DebugMode)
                Debug.Log("Sensibilité en dur: " + PlayerController.lookSensitivity);
            return;
        }
        else if(settingType == SettingType.SoundEffect && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetSFXVolume(sliderValueF/100f);
            if (DebugMode)
                Debug.Log("SFX volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Master && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetMasterVolume(sliderValueF/100f);
            SoundsManagerScript.instance.currentAudioMixerValue = sliderValueF / 100f;
            Debug.Log(SoundsManagerScript.instance.currentAudioMixerValue);
            if (DebugMode)
                Debug.Log("Master volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Music && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetMusicsVolume(sliderValueF / 100f);
            if (DebugMode)
                Debug.Log("Music volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Ambiant && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetAmbienceVolume(sliderValueF / 100f);
            if (DebugMode)
                Debug.Log("Ambience volume modifié: " + sliderValueF);
            return;
        }
    }

}
