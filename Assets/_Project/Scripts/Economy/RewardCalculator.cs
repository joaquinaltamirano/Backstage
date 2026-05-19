public static class RewardCalculator
{
    public static int CalculateXP(int resolvedIncidents, int finalChaos)
    {
        int xp = resolvedIncidents * 10;

        xp -= finalChaos;

        if (xp < 0)
        {
            xp = 0;
        }

        return xp;
    }

    public static int CalculateCoins(int resolvedIncidents)
    {
        return resolvedIncidents * 2;
    }
}