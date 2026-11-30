using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    //Config
    [Header("Config")]
    public GameObject[] checkpoints;

    //Returns normalised percentage between 0f, 1f.
    public float PercentageToNextCheckpoint(int nextCheckpoint, Vector3 inputPosition) 
    {
        //Gather Checkpoints.
        int lastIndex = (nextCheckpoint - 1 + checkpoints.Length) % checkpoints.Length;
        int nextIndex = nextCheckpoint % checkpoints.Length;
        Vector3 lastCheckpointPosition = checkpoints[lastIndex].gameObject.transform.position;
        Vector3 nextCheckpointPosition = checkpoints[nextIndex].gameObject.transform.position;

        //Find direction & length of path and player.
        Vector3 path = nextCheckpointPosition - lastCheckpointPosition;
        Vector3 relativePlayerPosition = inputPosition - lastCheckpointPosition;

        //Project object position along path.
        float progress = Vector3.Dot(relativePlayerPosition, path) / Vector3.Dot(path, path);

        return Mathf.Clamp(progress, 0f, 1f);
    }
}
