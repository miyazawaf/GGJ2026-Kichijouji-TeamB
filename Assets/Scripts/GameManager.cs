using UnityEngine;

public class GameManager
{
    public static bool IsSceneReady { get; private set; }

    public static void SetSceneReady(bool ready)
    {
        IsSceneReady = ready;
    }
}
