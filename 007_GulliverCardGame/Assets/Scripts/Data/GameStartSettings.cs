using UnityEngine;

public enum StartingPlayerMode
{
    Random,
    Human,
    AI
}

public static class GameStartSettings
{
    public static int? PlayerCount { get; set; }
    public static StartingPlayerMode StartMode { get; set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        PlayerCount = null;
        StartMode = StartingPlayerMode.Random;
    }
}
