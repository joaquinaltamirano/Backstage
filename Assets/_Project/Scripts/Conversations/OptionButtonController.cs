using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionButtonController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text optionText;

    [SerializeField]
    private Button button;

    [SerializeField]
    private GameObject coinCost;

    [SerializeField]
    private TMP_Text coinCostText;

    private PlayerOption option;

    private Action<PlayerOption> callback;

    public void Initialize(
        PlayerOption option,
        Action<PlayerOption> callback
    )
    {
        this.option = option;
        this.callback = callback;

        optionText.text =
    option.OptionText;

        SetupCoinDisplay();

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            OnClick
        );
    }

    private void OnClick()
    {
        callback?.Invoke(
            option
        );
    }

    private void SetupCoinDisplay()
    {
        int value =
            option.CoinReward;

        coinCost.SetActive(
            value != 0
        );

        if (value == 0)
            return;

        coinCostText.text =
            value > 0
            ? $"+{value}"
            : value.ToString();

        coinCostText.color =
            value > 0
            ? Color.green
            : Color.red;

        if (
            value < 0
            &&
            SaveManager
                .Instance
                .CurrentSave
                .Coins
                <
                Mathf.Abs(value)
        )
        {
            button.interactable =
                false;
        }
    }
}