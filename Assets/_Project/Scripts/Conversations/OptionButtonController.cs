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
}