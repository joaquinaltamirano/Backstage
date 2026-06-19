using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventOptionController
    : MonoBehaviour
{
    [SerializeField]
    private TMP_Text
        optionText;

    [SerializeField]
    private TMP_Text
        earnText;

    [SerializeField]
    private TMP_Text
        durationText;

    [SerializeField]
    private Image
    difficultyImage;

    [SerializeField]
    private Sprite
        easySprite;

    [SerializeField]
    private Sprite
        mediumSprite;

    [SerializeField]
    private Sprite
        hardSprite;

    [SerializeField]
    private Button
        button;

    private EventData eventData;

    public void Initialize(
        EventData data,
        Action<EventData> callback
    )
    {
        eventData = data;

        optionText.text =
            data.EventName;

        earnText.text =
            $"+{data.CoinReward}";

        durationText.text =
            $"{data.DurationMinutes} min";

        RefreshDifficulty();

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => callback?.Invoke(
                eventData
            )
        );
    }

    private void RefreshDifficulty()
    {
        switch (
            eventData.Difficulty
        )
        {
            case EventDifficulty.Easy:

                difficultyImage.sprite =
                    easySprite;

                break;

            case EventDifficulty.Medium:

                difficultyImage.sprite =
                    mediumSprite;

                break;

            case EventDifficulty.Hard:

                difficultyImage.sprite =
                    hardSprite;

                break;
        }
    }
}