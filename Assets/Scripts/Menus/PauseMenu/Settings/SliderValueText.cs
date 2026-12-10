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
        if (valueText == null) valueText = GetComponent<TMP_Text>();
        sliderValueF = sliderValue.value;
    }

    void Update()
    {
        sliderValueF = sliderValue.value;
        valueTextString = (int)sliderValueF + "%";
        valueText.text = valueTextString;
    }
    
}
