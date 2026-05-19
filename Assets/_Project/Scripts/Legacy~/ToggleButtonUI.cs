using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ToggleButtonUI : MonoBehaviour
{
    public Image background;
    public TextMeshProUGUI label;

    public Sprite pinkSprite;
    public Sprite purpleSprite;

    public Color selectedTextColor = Color.white;
    public Color normalTextColor = Color.yellow;

    public void SetSelected(bool selected)
    {
        background.sprite = selected ? pinkSprite : purpleSprite;
        label.color = selected ? selectedTextColor : normalTextColor;
    }
}