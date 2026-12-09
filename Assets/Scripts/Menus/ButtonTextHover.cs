using UnityEngine;
using TMPro;
public class ButtonTextHover : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Color hoverColor = Color.darkGreen;
    [SerializeField] private Color normalColor = Color.white;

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
    }

    public void OnPointerExit()
    {
        highlighted = false;
        if(!selected)
        buttonText.color = normalColor;
        else buttonText.color = hoverColor;
    }

    public void OnSelect()
    {
        selected = true;
        buttonText.color = hoverColor;
    }

    public void OnDeselect()
    {
        selected = false;
        buttonText.color = normalColor;
    }
}
