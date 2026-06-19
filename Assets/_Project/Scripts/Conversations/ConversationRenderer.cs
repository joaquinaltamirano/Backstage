using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ConversationRenderer : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform content;

    [SerializeField]
    private ScrollRect scrollRect;

    [SerializeField]
    private GameObject enemyMessagePrefab;

    [SerializeField]
    private GameObject playerMessagePrefab;

    [SerializeField]
    private GameObject imageBubblePrefab;

    [SerializeField]
    private GameObject verticalOptionPrefab;

    [SerializeField]
    private GameObject
    eventOptionPrefab;

    private EventData
    pendingEvent;

    private ConversationDefinition currentConversation;
    private ChatData currentChat;

    private int currentBlockIndex;

    private ConversationSaveData CurrentState =>
    ConversationService.Instance.GetConversationState(currentConversation.ChatId);

    public void RenderConversation(
    ConversationDefinition conversation
)
    {
        if (conversation == null)
        {
            Debug.LogWarning(
                "Conversation missing."
            );

            return;
        }

        currentConversation =
            conversation;

        RebuildConversation();
    }

    private void RebuildConversation()
    {
        var state =
            CurrentState;

        if (state == null)
        {
            currentBlockIndex = 0;

            RenderCurrentBlock();

            return;
        }

        currentBlockIndex = 0;

        for (
            int i = 0;
            i < state.SelectedOptions.Count;
            i++
        )
        {
            ConversationBlock block =
                currentConversation
                .Blocks[
                    currentBlockIndex
                ];

            foreach (
                string message
                in block.EnemyMessages
            )
            {
                SpawnEnemyMessage(
                    message
                );
            }

            int optionIndex =
                state
                .SelectedOptions[i];

            if (
                optionIndex < 0
                ||
                optionIndex >=
                block.Options.Count
            )
            {
                Debug.LogError(
                    $"Invalid option index: {optionIndex}"
                );

                return;
            }

            PlayerOption option =
                block.Options[
                    optionIndex
                ];

            SpawnPlayerMessage(
                option
                .PlayerBubbleText
            );

            currentBlockIndex =
                option
                .NextBlockIndex;
        }

        if (
            state.IsCompleted
        )
        {
            if (
                currentBlockIndex >= 0
                &&
                currentBlockIndex <
                currentConversation
                .Blocks.Count
            )
            {
                ConversationBlock block =
                    currentConversation
                    .Blocks[
                        currentBlockIndex
                    ];

                foreach (
                    string message
                    in block.EnemyMessages
                )
                {
                    SpawnEnemyMessage(
                        message
                    );
                }
            }

            return;
        }

        currentBlockIndex =
            Mathf.Max(
                0,
                state
                .CurrentBlockIndex
            );

        RenderCurrentBlock();
    }

    private void RenderCurrentBlock()
    {
        if (currentBlockIndex < 0 || currentBlockIndex >= currentConversation.Blocks.Count)
        {
            Debug.LogError($"Invalid block index: {currentBlockIndex}");

            return;
        }

        ConversationBlock block =
            currentConversation
            .Blocks[
                currentBlockIndex
            ];

        foreach (
            string message
            in block.EnemyMessages
        )
        {
            SpawnEnemyMessage(
                message
            );
        }

        if (
            block.Image != null
        )
        {
            SpawnImageMessage(
                block.Image
            );
        }

        if (
    block.Type ==
    ConversationBlockType.EventChoice
)
        {
            foreach (
                EventData evt
                in block.Events
            )
            {
                SpawnEventOption(
                    evt
                );
            }

            if (
                block.NextBlockIndex >= 0
                &&
                block.NextBlockIndex <
                currentConversation
                    .Blocks.Count
            )
            {
                ConversationBlock nextBlock =
                    currentConversation
                    .Blocks[
                        block.NextBlockIndex
                    ];

                foreach (
                    string message
                    in nextBlock
                        .EnemyMessages
                )
                {
                    SpawnEnemyMessage(
                        message
                    );
                }

                if (
                    nextBlock.Image != null
                )
                {
                    SpawnImageMessage(
                        nextBlock.Image
                    );
                }
            }
        }
        else
        {
            foreach (
                PlayerOption option
                in block.Options
            )
            {
                SpawnOption(
                    option
                );
            }
        }

        bool hasOptions =
    block.Options.Count > 0;

        bool hasEvents =
            block.Events.Count > 0;

        if (
    !hasOptions
    &&
    !hasEvents
    &&
    block.NextBlockIndex >= 0
)
        {
            currentBlockIndex =
                block.NextBlockIndex;

            RenderCurrentBlock();

            return;
        }

if (
    !hasOptions
    &&
    !hasEvents
)
        {
            if (block.NextBlockIndex >= 0)
            {
                currentBlockIndex =
                    block.NextBlockIndex;

                RenderCurrentBlock();

                return;
            }

            if (pendingEvent != null)
            {
                LaunchSelectedEvent();

                return;
            }
        }

    }

    private void SpawnImageMessage(
    Sprite image
)
    {
        GameObject obj =
            Instantiate(
                imageBubblePrefab,
                content
            );

        ImageBubbleView view =
            obj.GetComponent<
                ImageBubbleView>();

        if (
            view != null
        )
        {
            view.SetImage(
                image
            );
        }

        StartCoroutine(
            ScrollToBottom()
        );
    }

    private void SpawnOption(PlayerOption option)
    {
        GameObject obj =
            Instantiate(
                verticalOptionPrefab,
                content
            );

        OptionButtonController controller =
            obj.GetComponent<
                OptionButtonController>();

        controller.Initialize(
            option,
            OnOptionSelected
        );

        StartCoroutine(
        ScrollToBottom()
);
    }

    private void SpawnPlayerMessage(
    string text
)
    {
        GameObject obj =
            Instantiate(
                playerMessagePrefab,
                content
            );

        TMP_Text label =
            obj.GetComponentInChildren<
                TMP_Text>();

        if (label != null)
        {
            label.text = text;
        }

        StartCoroutine(
    ScrollToBottom()
);
    }

    private void OnOptionSelected(
    PlayerOption option
)
    {
        ClearOptions();

        SpawnPlayerMessage(
            option.PlayerBubbleText
        );

        SaveManager
            .Instance
            .CurrentSave
            .Coins +=
                option.CoinReward;

        ConversationBlock block =
            currentConversation
            .Blocks[
                currentBlockIndex
            ];

        int optionIndex =
            block.Options.IndexOf(
                option
            );

        if (CurrentState != null)
        {
            CurrentState
                .SelectedOptions
                .Add(
                    optionIndex
                );

            CurrentState
                .CurrentBlockIndex =
                    option.NextBlockIndex;
        }

        SaveManager
            .Instance
            .SaveGame();

        if (
            option.NextBlockIndex < 0
        )
        {
            CompleteConversation();

            return;
        }

        currentBlockIndex =
            option.NextBlockIndex;

        RenderCurrentBlock();
    }

    private void SpawnEventOption(
    EventData eventData
)
    {
        GameObject obj =
            Instantiate(
                eventOptionPrefab,
                content
            );

        EventOptionController
            controller =
                obj.GetComponent<
                    EventOptionController>();

        controller.Initialize(
            eventData,
            OnEventSelected
        );
    }

    private void OnEventSelected(
    EventData eventData
)
    {
        pendingEvent =
            eventData;

        ClearOptions();

        ConversationBlock block =
            currentConversation
            .Blocks[currentBlockIndex];

        if (block.NextBlockIndex >= 0)
        {
            currentBlockIndex =
                block.NextBlockIndex;

            RenderCurrentBlock();

            return;
        }

        LaunchSelectedEvent();
    }

    private void LaunchSelectedEvent()
    {
        GameManager
            .Instance
            .SelectedEvent =
                pendingEvent;

        pendingEvent = null;

        ScreenManager
            .Instance
            .OpenScreen(
                ScreenManager
                .ScreenType
                .Simulation
            );
    }

    private void ClearOptions()
    {
        OptionButtonController[]
            options =
                content.GetComponentsInChildren<
                    OptionButtonController>();

        foreach (
            var option
            in options
        )
        {
            Destroy(
                option.gameObject
            );
        }
    }

    private void CompleteConversation()
    {
        PlayerSaveData save =
            SaveManager
            .Instance
            .CurrentSave;

        if (
            !save.CompletedConversations
            .Contains(
                currentConversation
                .ConversationId
            )
        )
        {
            save.CompletedConversations
                .Add(
                    currentConversation
                    .ConversationId
                );
        }

        if (CurrentState != null)
        {
            CurrentState.IsCompleted =
                true;
        }

        SaveManager
            .Instance
            .SaveGame();
    }

    private void
    SpawnEnemyMessage(
        string text
    )
    {
        GameObject obj =
            Instantiate(
                enemyMessagePrefab,
                content
            );

        EnemyMessageView view =
    obj.GetComponent<EnemyMessageView>();

        if (
            view != null
            &&
            currentChat != null
        )
        {
            if (
    currentChat.ChatId == "work"
)
            {
                view.SetAvatar(
                    ChatController
                    .Instance
                    .BossAvatar
                );
            }
            else
            {
                view.SetAvatar(
                    ChatController
                    .Instance
                    .GetAvatar(
                        currentChat.ChatType
                    )
                );
            }
        }

        TMP_Text label =
            obj.GetComponentInChildren
            <TMP_Text>();

        if (
            label != null
        )
        {
            label.text =
                text;
        }


        StartCoroutine(
            ScrollToBottom()
        );
    }

    private IEnumerator ScrollToBottom()
    {
        yield return null;
        yield return new WaitForEndOfFrame();

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder
            .ForceRebuildLayoutImmediate(
                content.GetComponent<RectTransform>()
            );

        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }

    public void SetChat(
    ChatData chat
)
    {
        currentChat = chat;
    }
}