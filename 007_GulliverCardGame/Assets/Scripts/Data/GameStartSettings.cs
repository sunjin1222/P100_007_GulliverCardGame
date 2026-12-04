using UnityEngine;

public static class GameStartSettings
{
    public static int? PlayerCount { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        PlayerCount = null;
    }
}
