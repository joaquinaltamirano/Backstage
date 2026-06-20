using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class SkillsPanelController : MonoBehaviour
{
    private const int MAX_LEVEL = 5;
    private const int XP_PER_LEVEL = 5;

    [SerializeField] private TMP_Text roadiePointsText;

    [Header("Skill Views")]
    [SerializeField] private SkillView ambitionView;
    [SerializeField] private SkillView authorityView;
    [SerializeField] private SkillView speedView;
    [SerializeField] private SkillView chaosControlView;

    private PlayerSaveData Save =>
        SaveManager.Instance.CurrentSave;

    private void OnEnable()
    {
        InitializeSkills();
        ConfigureButtons();
        Refresh();
    }

    private void ConfigureButtons()
    {
        ambitionView.AddButton.onClick.RemoveAllListeners();
        authorityView.AddButton.onClick.RemoveAllListeners();
        speedView.AddButton.onClick.RemoveAllListeners();
        chaosControlView.AddButton.onClick.RemoveAllListeners();

        ambitionView.AddButton.onClick.AddListener(
            () => AddXP(SkillType.Ambition));

        authorityView.AddButton.onClick.AddListener(
            () => AddXP(SkillType.Authority));

        speedView.AddButton.onClick.AddListener(
            () => AddXP(SkillType.Speed));

        chaosControlView.AddButton.onClick.AddListener(
            () => AddXP(SkillType.ChaosControl));
    }

    private void InitializeSkills()
    {
        foreach (SkillType type in System.Enum.GetValues(typeof(SkillType)))
        {
            if (GetSkill(type) == null)
            {
                Save.Skills.Add(
                    new SkillSaveData
                    {
                        Type = type,
                        Level = 0,
                        XP = 0
                    });
            }
        }
    }

    private SkillSaveData GetSkill(
        SkillType type)
    {
        return Save.Skills
            .FirstOrDefault(
                s => s.Type == type);
    }

    private void AddXP(
        SkillType type)
    {
        if (Save.RoadiePoints <= 0)
        {
            return;
        }

        SkillSaveData skill =
            GetSkill(type);

        if (skill == null)
        {
            return;
        }

        if (skill.Level >= MAX_LEVEL)
        {
            return;
        }

        Save.RoadiePoints--;

        skill.XP++;

        if (skill.XP >= XP_PER_LEVEL)
        {
            skill.XP = 0;
            skill.Level++;
        }

        SaveManager.Instance.SaveGame();

        Refresh();
    }

    private void Refresh()
    {
        roadiePointsText.text =
            Save.RoadiePoints.ToString();

        RefreshSkill(
            ambitionView,
            GetSkill(SkillType.Ambition),
            "AMBITION");

        RefreshSkill(
            authorityView,
            GetSkill(SkillType.Authority),
            "AUTHORITY");

        RefreshSkill(
            speedView,
            GetSkill(SkillType.Speed),
            "SPEED");

        RefreshSkill(
            chaosControlView,
            GetSkill(SkillType.ChaosControl),
            "CHAOS CONTROL");
    }

    private void RefreshSkill(
        SkillView view,
        SkillSaveData skill,
        string displayName)
    {
        bool canUpgrade =
            Save.RoadiePoints > 0 &&
            skill.Level < MAX_LEVEL;

        view.SetData(
            displayName,
            skill.Level,
            skill.XP,
            XP_PER_LEVEL,
            canUpgrade);
    }
}