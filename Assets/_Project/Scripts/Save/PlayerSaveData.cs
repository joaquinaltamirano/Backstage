using System.Collections.Generic;

[System.Serializable]
public class PlayerSaveData
{
    public int Level;
    public int XP;
    public int Coins;

    public int RoadiePoints;
    public string CurrentBadgeId;

    public List<string> UnlockedBadges;
    public List<string> UnlockedChats = new();
    public List<string> UnreadChats = new();
    public string LastOpenedChatId = "";

    public List<string> CompletedConversations = new();
    public List<ConversationSaveData> ActiveConversations = new();

    public List<string> UnlockedScreens;
    public List<string> PendingNotifications;

    public List<SkillSaveData> Skills;
    public PlayerStatsData Stats;
    public List<string> UnlockedItems;

    public List<string> OwnedCosmetics;

    public string EquippedHairHat;
    public string EquippedCoolStuff;
    public string EquippedShirt;
    public string EquippedCoat;
    public string EquippedTrousers;
    public string EquippedShoes;
    public string EquippedAura;

    public bool MusicEnabled;
    public bool SoundEnabled;

    public PlayerFlags Flags;

    public string Language;

    public PlayerSaveData()
    {
        Level = 0;
        XP = 0;
        Coins = 0;

        RoadiePoints = 0;

        CurrentBadgeId = "badge_0";

        UnlockedBadges = new List<string>();
        UnlockedChats = new List<string>();

        ActiveConversations = new();

        CompletedConversations = new();

        UnlockedScreens = new List<string>();
        PendingNotifications = new List<string>();

        Skills = new();
        Stats = new PlayerStatsData();
        UnlockedItems = new();
        
    OwnedCosmetics = new List<string>();

        EquippedHairHat = "";
        EquippedCoolStuff = "";
        EquippedShirt = "";
        EquippedCoat = "";
        EquippedTrousers = "";
        EquippedShoes = "";
        EquippedAura = "";

        Flags = new PlayerFlags();

        MusicEnabled = true;
        SoundEnabled = true;

        Language = "ES";
    }
}