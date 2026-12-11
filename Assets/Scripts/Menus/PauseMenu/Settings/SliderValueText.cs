using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SliderValueText : MonoBehaviour
{
    TMP_Text valueText;
    string valueTextString;
    [SerializeField] Slider sliderValue;
    float sliderValueF;

    void Awake()
    {
        if (valueText == null) valueText = GetComponentInChildren<TMP_Text>();
        sliderValueF = sliderValue.value;
    }

    public void UpdateValue()
    {
        sliderValueF = sliderValue.value;
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;
    }
    
}
