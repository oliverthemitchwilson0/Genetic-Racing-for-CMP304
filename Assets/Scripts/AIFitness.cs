using UnityEngine;

public class AIFitness : MonoBehaviour
{
    //Config
    [Header("Weighting Values")]
    public FitnessConfig weightConfig;

    private CheckpointManager checkpointManager;

    //Members
    private int checkpointsReached { get; set; } = 0;
    private int nextCheckpoint { get; set; } = 0;
    private int lapsCompleted { get; set; } = 0;
    private float timeAlive { get; set; } = 0;

    private void Start()
    {
        checkpointManager = GameObject.Find("Checkpoint Manager").GetComponent<CheckpointManager>();
    }

    private void FixedUpdate()
    {
        if (!IsActive()) return;
        TrackData();
        if(lapsCompleted >= 3) GetComponent<AIController>().SetActive(false);
    }

    public void SignalCheckpointReached(int checkpointIndex, bool finishLine) 
    {
        if (!IsActive()) return;

        if(checkpointIndex == nextCheckpoint) 
        {
            checkpointsReached++;
            nextCheckpoint++;

            //Finish Line Logic
            if (finishLine) 
            {
                lapsCompleted++;
                nextCheckpoint = 0;
            }
        }
    }

    public int EvaluateFitness() 
    {
        int fitness = 0;

        //Total checkpoints reached.
        fitness += checkpointsReached * weightConfig.checkpointWeight;

        //Distance to next checkpoint.
        fitness += Mathf.RoundToInt(checkpointManager.PercentageToNextCheckpoint(nextCheckpoint, gameObject.transform.position) * weightConfig.checkpointWeight);

        fitness += (lapsCompleted >= 3) ? Mathf.RoundToInt(weightConfig.fastTimeWeight / timeAlive) : 0;
        return fitness;
    }

    private bool IsActive()
    {
        return GetComponent<AIController>().isActive;
    }

    private void TrackData() 
    {
        timeAlive += Time.fixedDeltaTime;
    }

    public float FinishTime() 
    {
        if(lapsCompleted >= 3) 
        {
            return timeAlive;
        }
        return 0f;
    }
}
