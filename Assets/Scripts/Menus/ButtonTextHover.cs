using UnityEngine;
using TMPro;
public class ButtonTextHover : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Color hoverColor = Color.darkGreen;
    [SerializeField] private Color normalColor = Color.white;

    private void Awake()
    {
        if (buttonText == null)
        {
            buttonText = GetComponentInChildren<TextMeshProUGUI>();
        }
    }

    public void OnPointerEnter()
    {
        buttonText.color = hoverColor;
    }

    public void OnPointerExit()
    {
        buttonText.color = normalColor;
    }
}
