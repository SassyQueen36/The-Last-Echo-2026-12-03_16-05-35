using UnityEngine;

public static class CheckpointManager
{
    public static bool hasCheckpoint = false;
    public static Vector3 lastCheckpointPosition;

    public static void SetCheckpoint(Vector3 pos)
    {
        lastCheckpointPosition = pos;
        hasCheckpoint = true;
    }

    public static void ClearCheckpoint()
    {
        hasCheckpoint = false;
    }
}