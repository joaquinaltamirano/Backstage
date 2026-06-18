using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class
ConversationService
    : MonoBehaviour
{
    public static
        ConversationService
        Instance;

    [SerializeField]
    private
    ConversationDatabase database;

    private PlayerSaveData
        Save =>
        SaveManager
        .Instance
        .CurrentSave;

    private void Awake()
    {
        if (
            Instance == null
        )
        {
            Instance =
                this;
        }
        else
        {
            Destroy(
                gameObject
            );
        }
    }

    public void
    GenerateNewChats()
    {
        if (
            database == null
        )
        {
            Debug.LogError(
                "ConversationDatabase missing."
            );

            return;
        }

        List<ConversationDefinition> candidates = GetEligibleConversations();

        if (candidates.Count == 0)
        {
            return;
        }

        int maxChats =
            Random.Range(
                1,
                3
            );

        candidates =
            candidates
            .OrderBy(
                x =>
                Random.value
            )
            .Take(
                maxChats
            )
            .ToList();

        foreach (
            var conversation
            in candidates
        )
        {
            AssignConversation(
                conversation
            );
        }

        SaveManager
            .Instance
            .SaveGame();

        ChatController
            .Instance
            ?.RefreshChats();
    }

    private List<ConversationDefinition>GetEligibleConversations()
    {
        int level =
            Save.Level;

        return database
            .Conversations
            .Where(
                c =>
                    level
                    >=
                    c.UnlockLevel

                    &&

                    !Save
                    .CompletedConversations
                    .Contains(
                        c
                        .ConversationId
                    )
            )
            .ToList();
    }

    private void AssignConversation(ConversationDefinition conversation)
    {
        ConversationSaveData
            existing =
            Save
            .ActiveConversations
            .Find(
                c =>
                c.ChatId
                ==
                conversation
                .ChatId
            );

        int order = GetNextMessageOrder();

        if (existing != null)
        {
            existing.ConversationId =
                conversation.ConversationId;

            existing.MessageOrder =
                order;

            existing.CurrentBlockIndex = 0;

            existing.IsCompleted = false;

            existing.SelectedOptions.Clear();
        }
        else
        {
            Save
            .ActiveConversations
            .Add(
                new
                ConversationSaveData()
                {
                    ChatId =
                        conversation
                        .ChatId,

                    ConversationId =
                        conversation
                        .ConversationId,

                    MessageOrder =
                        order
                }
            );
        }

        ChatService
            .Instance
            .UnlockChat(
                conversation
                .ChatId
            );
    }

    private int GetNextMessageOrder()
    {
        if (
            Save
            .ActiveConversations
            .Count
            == 0
        )
        {
            return 1;
        }

        return Save
            .ActiveConversations
            .Max(
                c =>
                c
                .MessageOrder
            ) + 1;
    }

    public ConversationDefinition GetConversation(string chatId)
    {
        // 1. Buscar conversación activa
        ConversationSaveData active =
            Save.ActiveConversations
            .Find(
                c =>
                c.ChatId
                == chatId
            );

        // 2. Si existe, devolverla
        if (active != null)
        {
            ConversationDefinition assigned =
                database.Conversations
                .Find(
                    c =>
                    c.ConversationId
                    ==
                    active
                    .ConversationId
                );

            if (assigned != null)
            {
                return assigned;
            }
        }

        // 3. Fallback:
        // buscar intro/default del chat
        ConversationDefinition fallback =
            database.Conversations
            .Find(
                c =>
                c.ChatId
                == chatId
                &&
                c.IsIntro
            );

        return fallback;
    }

    public void InitializeConversations()
    {
        if (
            database == null
        )
        {
            Debug.LogWarning(
                "ConversationDatabase missing."
            );

            return;
        }

        if (
            Save == null
        )
        {
            return;
        }

        foreach (
            ConversationDefinition conversation
            in database.Conversations
        )
        {
            if (!conversation.IsIntro)
            {
                continue;
            }

            bool exists =
                Save.ActiveConversations
                .Exists(
                    c =>
                    c.ChatId
                    ==
                    conversation.ChatId
                );

            if (exists)
            {
                continue;
            }

            Save.ActiveConversations.Add(new ConversationSaveData()
                {
                    ChatId = conversation.ChatId,

                    ConversationId = conversation.ConversationId,

                    MessageOrder = 0,

                    CurrentBlockIndex = 0,

                    IsCompleted = false,

                    SelectedOptions = new()
                }
            );
        }
    }

    public ConversationSaveData GetConversationState(string chatId)
    {
        return Save
            .ActiveConversations
            .Find(c => c.ChatId == chatId);
    }
}