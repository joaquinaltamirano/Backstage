using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class
ConversationRenderer
    : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform
        content;

    [SerializeField]
    private ScrollRect scrollRect;

    [SerializeField]
    private GameObject
        enemyMessagePrefab;

    [SerializeField]
    private GameObject playerMessagePrefab;

    [SerializeField]
    private GameObject verticalOptionPrefab;



    private ConversationDefinition currentConversation;
    private ChatData currentChat;

    private int currentBlockIndex;

    public void RenderConversation(
     ConversationDefinition conversation
 )
    {
        if (
            conversation == null
        )
        {
            Debug.LogWarning(
                "Conversation missing."
            );

            return;
        }

        currentConversation =
            conversation;

        currentBlockIndex = 0;

        RenderCurrentBlock();
    }

    private void RenderCurrentBlock()
    {
        Debug.Log(
    $"Current Block: {currentBlockIndex}"
);

        if (
    currentBlockIndex < 0
    ||
    currentBlockIndex >=
    currentConversation.Blocks.Count
)
        {
            Debug.LogError(
                $"Invalid block index: {currentBlockIndex}"
            );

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

    private void SpawnOption(
    PlayerOption option
)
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

        if (
            option.NextBlockIndex < 0
        )
        {
            CompleteConversation();

            return;
        }

        Debug.Log(
    $"Selected Option -> Next Block: {option.NextBlockIndex}"
);

        currentBlockIndex =
            option.NextBlockIndex;

        RenderCurrentBlock();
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

        save.ActiveConversations
            .RemoveAll(
                c =>
                c.ConversationId ==
                currentConversation
                .ConversationId
            );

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

        Debug.Log(
            $"View: {view}"
        );

        Debug.Log(
            $"Chat: {currentChat}"
        );

        if (
            view != null
            &&
            currentChat != null
        )
        {
            view.SetAvatar(
                ChatController
                .Instance
                .GetAvatar(
                    currentChat.ChatType
                )
            );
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