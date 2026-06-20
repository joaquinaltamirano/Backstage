using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillView : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    [SerializeField] private TMP_Text skillText;
    [SerializeField] private TMP_Text levelText;

    [SerializeField] private Button addButton;
    [SerializeField] private Button infoButton;

    public Button AddButton => addButton;
    public Button InfoButton => infoButton;

    public void SetData(
        string skillName,
        int level,
        int currentXP,
        int xpRequired,
        bool canUpgrade)
    {
        skillText.text =
            skillName;

        levelText.text =
            $"LVL {level}";

        fillImage.fillAmount =
            (float)currentXP /
            xpRequired;

        addButton.interactable =
            canUpgrade;
    }
}