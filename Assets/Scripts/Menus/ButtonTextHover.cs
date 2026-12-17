using UnityEngine;
using TMPro;
public class ButtonTextHover : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Color hoverColor = Color.darkGreen;
    [SerializeField] private Color normalColor = Color.white;

    [SerializeField] private SoundData soundData;

    private bool highlighted = false;
    private bool selected = false;

    private void Awake()
    {
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    private void OnEnable()
    {
        buttonText.color = normalColor;
        highlighted = false;
        selected = false;
    }

    public void OnPointerEnter()
    {
        highlighted = true;
        buttonText.color = hoverColor;
        
        AudioClip clip = soundData.Clips[0];
        SoundsManagerScript.instance.PlaySFX(SoundsManagerScript.instance.globalSource, clip);
    }

    public void OnPointerExit()
    {
        highlighted = false;
        AudioClip clip = soundData.Clips[1];
        SoundsManagerScript.instance.PlaySFX(SoundsManagerScript.instance.globalSource, clip);
        if (!selected)
        buttonText.color = normalColor;
        else buttonText.color = hoverColor;
    }

    public void OnSelect()
    {
        selected = true;
        buttonText.color = hoverColor;
        AudioClip clip = soundData.Clips[2];
        SoundsManagerScript.instance.PlaySFX(SoundsManagerScript.instance.globalSource, clip);
    }

    public void OnDeselect()
    {
        selected = false;
        buttonText.color = normalColor;
    }
}
