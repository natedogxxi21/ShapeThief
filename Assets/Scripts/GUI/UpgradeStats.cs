using Unity.Scripting.LifecycleManagement;

public static partial class UpgradeStats
{

    public static bool HasSmokeBomb = false;

    [AutoStaticsCleanup]
    public static float BonusTime = 0f;

    public static float BonusStamina = 0f;


    public static void ResetUpgrades()
    {
        HasSmokeBomb = false;
        BonusTime = 0f;
        BonusStamina = 0f;
    }
}