using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SliderValueText : MonoBehaviour
{
    TMP_Text valueText;
    private enum SettingType { Master, Music, SoundEffect, Sensitivity, Ambiant}
    [SerializeField] private SettingType settingType;
    string valueTextString;
    [SerializeField] Slider sliderValue;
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

            //Debug.Log("Sensi brute: " + PlayerController.lookSensitivity);
            sliderValueF = PlayerController.lookSensitivity*250;
            //Debug.Log("Sensi modifiée: " + sliderValueF);

        }
        if (settingType == SettingType.SoundEffect)
        {
            //Debug.Log("SFX volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetSFXVolume();
            //Debug.Log("SFX volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Master)
        {
            //Debug.Log("Master volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetMasterVolume();
            //Debug.Log("Master volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Music)
        {
            //Debug.Log("Music volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetMusicsVolume();
            //Debug.Log("Music volume modifié: " + sliderValueF);
        }
        if (settingType == SettingType.Ambiant)
        {
            //Debug.Log("Ambience volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundsManagerScript.instance.GetAmbienceVolume();
            //Debug.Log("Ambience volume modifié: " + sliderValueF);
        }
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;
        sliderValue.value = sliderValueF;


    }

    public void UpdateValue()
    {
        //Debug.Log($"UpdateValue appelé : {settingType}");
        //Debug.Log($"SoundsManager instance : {SoundsManagerScript.instance}");

        sliderValueF = sliderValue.value;
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;

        if (settingType == SettingType.Sensitivity)
        {
            PlayerController.lookSensitivity = sliderValueF / 250;
            //Debug.Log("Sensibilité en dur: " + PlayerController.lookSensitivity);
            return;
        }
        else if(settingType == SettingType.SoundEffect && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetSFXVolume(sliderValueF/100f);
            //Debug.Log("SFX volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Master && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetMasterVolume(sliderValueF/100f);
            //Debug.Log("Master volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Music && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetMusicsVolume(sliderValueF / 100f);
            //Debug.Log("Music volume modifié: " + sliderValueF);
            return;
        }
        else if (settingType == SettingType.Ambiant && SoundsManagerScript.instance != null)
        {
            SoundsManagerScript.instance.SetAmbienceVolume(sliderValueF / 100f);
            //Debug.Log("Ambience volume modifié: " + sliderValueF);
            return;
        }
    }

    //public float GetMasterVolume()
    //{
    //    SoundsManagerScript.instance.audioMixer.GetFloat("MasterVolume", out float volume);
    //    return Mathf.Pow(10, volume / 20f) * 100f;
    //}
    //
    //public float GetSFXVolume()
    //{
    //    audioMixer.GetFloat("SFX_Volume", out float volume);
    //    return Mathf.Pow(10, volume / 20f) * 100f;
    //}
    //
    //public float GetMusicsVolume()
    //{
    //    audioMixer.GetFloat("Musics_Volume", out float volume);
    //    return Mathf.Pow(10, volume / 20f) * 100f;
    //}
    //
    //public float GetAmbienceVolume()
    //{
    //    audioMixer.GetFloat("Ambience_Volume", out float volume);
    //    return Mathf.Pow(10, volume / 20f) * 100f;
    //}
}
