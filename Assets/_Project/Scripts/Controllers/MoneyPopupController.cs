using UnityEngine;
using UnityEngine.UI;

public class MoneyPopupController
    : MonoBehaviour
{
    private bool canClose;

    [Header("Background")]
    [SerializeField]
    private Button
        backgroundButton;

    [Header("Buttons")]
    [SerializeField]
    private Button
        coin25Button;

    [SerializeField]
    private Button
        coin500Button;

    [SerializeField]
    private Button
        coin1KButton;

    [SerializeField]
    private Button
        coin2KButton;

    private void Awake()
    {
        gameObject
            .SetActive(false);
    }

    private void Start()
    {
        backgroundButton
            .onClick
            .AddListener(
                ClosePopup
            );

        coin25Button
            .onClick
            .AddListener(
                () =>
                AddCoins(25)
            );

        coin500Button
            .onClick
            .AddListener(
                () =>
                AddCoins(500)
            );

        coin1KButton
            .onClick
            .AddListener(
                () =>
                AddCoins(1000)
            );

        coin2KButton
            .onClick
            .AddListener(
                () =>
                AddCoins(2000)
            );
    }

    public void OpenPopup()
    {
        gameObject
            .SetActive(true);

        canClose =
            false;

        CancelInvoke();

        Invoke(
            nameof(
                EnableClose
            ),
            0.1f
        );
    }

    public void ClosePopup()
    {
        if (!canClose)
            return;

        gameObject
            .SetActive(false);
    }

    private void AddCoins(
        int amount
    )
    {
        PlayerSaveData save =
            SaveManager
            .Instance
            .CurrentSave;

        save.Coins +=
            amount;

        SaveManager
            .Instance
            .SaveGame();

        SuiteController suite =
            FindFirstObjectByType
            <SuiteController>();

        if (suite != null)
        {
            suite
                .RefreshSuite();
        }

        Debug.Log(
            $"+{amount} coins"
        );
    }

    private void EnableClose()
    {
        canClose =
            true;
    }
}