using System;
using TMPro;
using Unity.IntegerTime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SimulationManager : MonoBehaviour
{
    //Config
    [Header("Simulation Config")]
    public float waveTimeLimit = 120f;
    public float simulationSpeed = 1f;
    public GameObject carPrefab;
    public int maxGenerations;
    public int populationCount;
    public int geneCount;
    public int eliteTransferRatio;
    public int tournamentSize;
    public CrossoverType crossoverType;
    public int mutateThreshold;
    public int geneMutateOffset;
    private bool logFitness;
    private bool drawRays;

    //Config - UI
    [Header("UI")]
    public TMP_InputField maxGenerationField;
    public TMP_InputField populationCountField;
    public Slider simSpeedSlider;
    public Slider eliteTransferRatioSlider;
    public Slider tournamentSizeSlider;
    public Slider mutateThresholdSlider;
    public Slider geneMutateOffsetSlider;
    public TextMeshProUGUI simSpeedFeedback;
    public TextMeshProUGUI eliteTransferRatioFeedback;
    public TextMeshProUGUI tournamentSizeFeedback;
    public TextMeshProUGUI mutateThresholdFeedback;
    public TextMeshProUGUI geneMutateOffsetFeedback;

    //Members
    private bool simulationInProgress { get; set; } = false;
    private float currentWaveTime = 0f;
    private GeneticAlgorithm<float> algorithm;
    private GameObject[] objects;
    private AIController[] controllers;
    private AIFitness[] aiFitness;

    //Members - Logging
    private readonly string fitnessFilename = "FitnessLog.csv";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string str = Application.persistentDataPath;
        Debug.Log(str);

        //Setup UI
        populationCountField.text = populationCount.ToString();
        maxGenerationField.text = maxGenerations.ToString();
        simSpeedSlider.value = simulationSpeed;
        eliteTransferRatioSlider.value = eliteTransferRatio;

        var tmax = tournamentSizeSlider.maxValue = populationCount * 0.1f;
        tournamentSize = Mathf.Clamp(tournamentSize, 2, Mathf.RoundToInt(tmax));
        tournamentSizeSlider.value = tournamentSize;

        mutateThresholdSlider.value = mutateThreshold;
        geneMutateOffsetSlider.value = geneMutateOffset;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
        UpdateSimulation();
    }

    public void BeginSimulation()
    {
        if (simulationInProgress) return;
        if (populationCount == 0) return;
        algorithm = new GeneticAlgorithm<float>(
            populationCount, 
            geneCount, 
            GeneGenerator, 
            OffsetMutation, 
            eliteTransferRatio, 
            tournamentSize, 
            crossoverType, 
            mutateThreshold
        );
        CreateNewSimulationObjects();
        simulationInProgress = true;

        //File Logging - Reset File.
        FileLogging.DeleteFile(fitnessFilename);
        string headerContent = "Generation, Best Fitness, Average Fitness, Total Cars Finished, Fastest Time, Slowest Time\n";
        FileLogging.CreateCSV(fitnessFilename, headerContent);
    }

    public void ResetSimulation()
    {
        algorithm = null;
        DestroySimulationObjects();
        simulationInProgress = false;
        currentWaveTime = 0f;
    }

    public void UpdateSimulation() 
    {
        if (!simulationInProgress) return;
        if (algorithm.generation > maxGenerations) 
        {
            Debug.Log("Simulation Finished");
            ResetSimulation();
            return;
        }

        currentWaveTime += Time.deltaTime;

        if (IsGenerationFinished())
        {
            AssignFitness();

            if(logFitness)
                LogGenerationData();

            algorithm.Process();

            DestroySimulationObjects();

            CreateNewSimulationObjects();

            currentWaveTime = 0f;
        }
    }

    //Assign each Induvidual's fitness with the evaluated fitness from simulation.
    private void AssignFitness() 
    {
        for (int i = 0; i < populationCount; i++)
        {
            algorithm.population[i].fitness = aiFitness[i].EvaluateFitness();
        }
    }

    private void CreateNewSimulationObjects() 
    {
        objects = new GameObject[populationCount];
        controllers = new AIController[populationCount];
        aiFitness = new AIFitness[populationCount];

        for (int i = 0; i < populationCount; i++)
        {
            objects[i] = Instantiate(carPrefab, transform.position, transform.rotation);
            controllers[i] = objects[i].GetComponent<AIController>();
            aiFitness[i] = objects[i].GetComponent<AIFitness>();
            controllers[i].genes = algorithm.population[i].genes;
        }

        SetControllerDrawRays(drawRays);
    }

    private bool IsGenerationFinished() 
    {
        int inactiveCounter = 0;
        for (int i = 0; i < populationCount; i++)
        {
            if (!controllers[i].isActive)
                inactiveCounter++;
        }

        return (inactiveCounter == populationCount) || currentWaveTime >= waveTimeLimit;
    }

    private void DestroySimulationObjects() 
    {
        if (objects != null)
        {
            for (int i = 0; i < populationCount; i++)
            {
                Destroy(objects[i]);
            }
        }

        objects = null;
        controllers = null;
        aiFitness = null;
    }

    float GeneGenerator()
    {
        return UnityEngine.Random.Range(-1f, 1f);
    }

    float OffsetMutation(float gene) 
    {
        float mutation = geneMutateOffset / 100f;
        return Math.Clamp(gene += UnityEngine.Random.Range(-mutation, mutation), -1f, 1f);
    }

    public void UpdateUI() 
    {
        //Pass UI Input to Simulation Settings
        Time.timeScale = simSpeedSlider.value;
        maxGenerations = int.Parse(maxGenerationField.text);
        populationCount = int.Parse(populationCountField.text);
        simulationSpeed = simSpeedSlider.value;
        eliteTransferRatio = Mathf.RoundToInt(eliteTransferRatioSlider.value);

        var tmax = tournamentSizeSlider.maxValue = populationCount * 0.1f; //Tournamnent's can only be 10% of the population
        tournamentSize = Mathf.RoundToInt(tournamentSizeSlider.value);

        mutateThreshold = Mathf.RoundToInt(mutateThresholdSlider.value);
        geneMutateOffset = Mathf.RoundToInt(geneMutateOffsetSlider.value);

        //Pass Simulation Settings to Feedback Text.
        simSpeedFeedback.text = Math.Round(simulationSpeed, 2).ToString();
        eliteTransferRatioFeedback.text = eliteTransferRatio.ToString() + "/100";
        tournamentSizeFeedback.text = tournamentSize.ToString();
        mutateThresholdFeedback.text = mutateThreshold.ToString() + "/100";
        geneMutateOffsetFeedback.text = geneMutateOffset.ToString() + "/100";
    }

    private void LogGenerationData() 
    {
        int totalCarsFinished = 0;
        float fastestTime = float.MaxValue;
        float slowestTime = 0f;
        for (int i = 0; i < populationCount; i++)
        {
            bool finished = aiFitness[i].HasFinished();
            if (finished)
            {
                totalCarsFinished++;

                float time = aiFitness[i].FinishTime();
                if (time > 0f && time < fastestTime)
                    fastestTime = time;

                if (time > slowestTime)
                    slowestTime = time;
            }
        }
        if(fastestTime == float.MaxValue) fastestTime = 0f;

        string[] bodyContent =
        {
            String.Join(",", algorithm.generation.ToString(), algorithm.GetBestFitness().ToString(), algorithm.GetAverageFitness().ToString(), totalCarsFinished.ToString(), fastestTime.ToString(), slowestTime.ToString()),
        };

        FileLogging.AppendCSV(fitnessFilename, bodyContent);
    }

    //UI

    public void OnLogFitnessToggle(bool value) 
    {
        logFitness = value;
    }

    public void OnCrossoverTypeSwitch(Int32 value)
    {
        crossoverType = (CrossoverType)value;
    }

    public void OnDrawInputVisuals(bool value) 
    {
        drawRays = value;
        if (objects != null)
            SetControllerDrawRays(value);
    }

    //Sets all draw rays in active controllers.
    public void SetControllerDrawRays(bool value) 
    {
        foreach (var controller in controllers) controller.SetDrawDebugRays(value);
    }
}
