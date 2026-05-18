using System.Collections.Generic;

[System.Serializable]
public class PlayerSaveData
{
    public int Level;
    public int XP;
    public int Coins;

    public int RoadiePoints;

    public List<string> UnlockedBadges;
    public List<string> UnlockedChats;

    public List<string> OwnedCosmetics;

    public string EquippedHairHat;
    public string EquippedCoolStuff;
    public string EquippedShirt;
    public string EquippedCoat;
    public string EquippedTrousers;
    public string EquippedShoes;
    public string EquippedAura;

    public int Ambition;
    public int ChaosControl;
    public int Authority;
    public int Speed;

    public bool MusicEnabled;
    public bool SoundEnabled;

    public string Language;

    public PlayerSaveData()
    {
        Level = 0;
        XP = 0;
        Coins = 0;

        RoadiePoints = 0;

        UnlockedBadges = new List<string>();
        UnlockedChats = new List<string>();

        OwnedCosmetics = new List<string>();

        EquippedHairHat = "";
        EquippedCoolStuff = "";
        EquippedShirt = "";
        EquippedCoat = "";
        EquippedTrousers = "";
        EquippedShoes = "";
        EquippedAura = "";

        Ambition = 0;
        ChaosControl = 0;
        Authority = 0;
        Speed = 0;

        MusicEnabled = true;
        SoundEnabled = true;

        Language = "ES";
    }
}