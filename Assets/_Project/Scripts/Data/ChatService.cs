using System.Collections.Generic;
using UnityEngine;

public class ChatService
    : MonoBehaviour
{
    public static ChatService
        Instance;

    [SerializeField]
    private ChatDatabase
        database;

    private List<ChatData>
        chats =
            new();

    private PlayerSaveData
        Save =>
        SaveManager
        .Instance
        .CurrentSave;

    private bool initialized;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Initialize()
    {
        if (initialized)
            return;

        if (database == null)
        {
            Debug.LogError(
                "ChatDatabase missing."
            );

            return;
        }

        if (
            SaveManager
            .Instance
            == null
        )
        {
            Debug.LogError(
                "SaveManager missing."
            );

            return;
        }

        if (Save == null)
        {
            Debug.LogError(
                "CurrentSave missing."
            );

            return;
        }

        BuildChats();

        initialized = true;

        Debug.Log(
            "ChatService initialized."
        );
    }

    private void BuildChats()
    {
        chats.Clear();

        foreach (
            ChatDefinition def
            in database.Chats
        )
        {
            bool unlocked =
                def.StartsUnlocked
                ||
                Save
                .UnlockedChats
                .Contains(
                    def.ChatId
                );

            ChatData chat =
                new ChatData()
                {
                    ChatId =
                        def.ChatId,

                    DisplayName =
                        def.DisplayName,

                    ChatType =
                        def.ChatType,

                    IsPermanent =
                        def.IsPermanent,

                    IsUnlocked =
                        unlocked,

                    HasUnreadMessages =
                        Save
                        .UnreadChats
                        .Contains(
                            def.ChatId
                        )
                };

            chats.Add(chat);
        }
    }

    public List<ChatData>
        GetChats()
    {
        return chats;
    }

    public void UnlockChat(
        string chatId
    )
    {
        ChatData chat =
            chats.Find(
                c =>
                c.ChatId
                == chatId
            );

        if (chat == null)
            return;

        if (chat.IsUnlocked)
            return;

        chat.IsUnlocked =
            true;

        chat.HasUnreadMessages =
            true;

        if (
            !Save
            .UnlockedChats
            .Contains(chatId)
        )
        {
            Save
                .UnlockedChats
                .Add(chatId);
        }

        if (
            !Save
            .UnreadChats
            .Contains(chatId)
        )
        {
            Save
                .UnreadChats
                .Add(chatId);
        }

        SaveManager
            .Instance
            .SaveGame();

        ChatController
            .Instance
            ?.RefreshChats();
    }

    public void MarkAsRead(
        string chatId
    )
    {
        ChatData chat =
            chats.Find(
                c =>
                c.ChatId
                == chatId
            );

        if (chat == null)
            return;

        chat.HasUnreadMessages =
            false;

        Save
            .UnreadChats
            .Remove(chatId);

        SaveManager
            .Instance
            .SaveGame();
    }

    public ChatDefinition
    GetDefinition(
        string chatId
    )
    {
        return database
            .Chats
            .Find(
                c =>
                c.ChatId
                ==
                chatId
            );
    }

    public ChatData GetChat(
    string chatId
)
    {
        return chats.Find(
            c =>
            c.ChatId ==
            chatId
        );
    }
}