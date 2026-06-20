using TMPro;
using UnityEngine;

public class StatView : MonoBehaviour
{
    [SerializeField] private TMP_Text statNameText;
    [SerializeField] private TMP_Text statValueText;

    public void SetData(
        string statName,
        string value)
    {
        statNameText.text =
            statName;

        statValueText.text =
            value;
    }
}