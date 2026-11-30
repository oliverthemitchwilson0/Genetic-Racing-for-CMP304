using UnityEngine;

[CreateAssetMenu(fileName = "FitnessConfig", menuName = "Scriptable Objects/FitnessConfig")]
public class FitnessConfig : ScriptableObject
{
    public int checkpointWeight;
    public int distanceToNextCheckpointWeight;
    public int fastTimeWeight;
}
