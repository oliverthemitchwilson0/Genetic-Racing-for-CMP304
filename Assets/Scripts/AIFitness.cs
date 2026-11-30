using UnityEngine;

public class AIFitness : MonoBehaviour
{
    //Config
    [Header("Weighting Values")]
    public FitnessConfig weightConfig;

    private AIController controller;
    private CheckpointManager checkpointManager;

    //Members
    private int checkpointsReached { get; set; } = 0;
    private int nextCheckpoint { get; set; } = 0;
    private int lapsCompleted { get; set; } = 0;
    private float timeAlive { get; set; } = 0;

    private void Start()
    {
        controller = GetComponent<AIController>();
        checkpointManager = GameObject.Find("Checkpoint Manager").GetComponent<CheckpointManager>();
    }

    private void FixedUpdate()
    {
        if (!IsActive()) return;
        TrackData();
    }
    
    //Records checkpoint reached data.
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
                if(lapsCompleted >= 3)
                    controller.SetActive(false);
            }
        }
    }

    //Evaluates AI Controller Fitness (Fitness Function)
    public int EvaluateFitness() 
    {
        int fitness = 0;

        //Gain fitness for each checkpoint reached around the track.
        fitness += checkpointsReached * weightConfig.checkpointWeight;

        //Gain fitness for the distance traveled to next cehckpoint.
        float percentageToNext = checkpointManager.PercentageToNextCheckpoint(nextCheckpoint, gameObject.transform.position);
        fitness += Mathf.RoundToInt(percentageToNext * weightConfig.distanceToNextCheckpointWeight);

        //Gain fitness for fast time completion, if track finish condition has been met (3 laps).
        fitness += (lapsCompleted >= 3) ? Mathf.RoundToInt(weightConfig.fastTimeWeight / timeAlive) : 0;
        return fitness;
    }

    private bool IsActive()
    {
        return controller.isActive;
    }

    private void TrackData() 
    {
        timeAlive += Time.fixedDeltaTime;
    }

    public bool HasFinished() 
    {
        return (lapsCompleted >= 3);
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
