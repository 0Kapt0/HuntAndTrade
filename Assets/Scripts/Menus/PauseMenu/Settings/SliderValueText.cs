using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SliderValueText : MonoBehaviour
{
    TMP_Text valueText;
    private enum SettingType { Master, music, soundEffect, sensitivity}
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
        if (settingType == SettingType.sensitivity)
        {

            Debug.Log("Sensi brute: " + PlayerController.lookSensitivity);
            sliderValueF = PlayerController.lookSensitivity*250;
            Debug.Log("Sensi modifiée: " + sliderValueF);

        }
        if (settingType == SettingType.soundEffect)
        {
            Debug.Log("Master volume brut: " + SoundManager.masterVolume);
            sliderValueF = SoundManager.masterVolume*100;
            Debug.Log("Master volume modifié: " + sliderValueF);
        }
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;
        sliderValue.value = sliderValueF;


    }

    public void UpdateValue()
    {
        sliderValueF = sliderValue.value;
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;

        if (settingType == SettingType.sensitivity)
        {
            PlayerController.lookSensitivity = sliderValueF / 250;
            Debug.Log("Sensibilité en dur: " + PlayerController.lookSensitivity);
        }
        if(settingType == SettingType.soundEffect)
        {
            SoundManager.masterVolume = sliderValueF / 100;
            Debug.Log("Sound effect: " + SoundManager.masterVolume);
        }
    }
    
}
