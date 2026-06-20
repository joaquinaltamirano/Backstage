using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoadieItemView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text missionText;

    public void SetData(
        Sprite sprite,
        string mission)
    {
        icon.sprite = sprite;
        missionText.text = mission;
    }
}