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
    public float simulationSpeed = 1f;
    public GameObject carPrefab;
    public int maxGenerations;
    public int populationCount;
    public int geneCount;
    public int transferRatio;
    public int tournamentSize;
    public int mutateThreshold;
    public int geneMutateOffset;
    private bool logFitness;
    private bool drawRays;

    //Config - UI
    [Header("UI")]
    public TMP_InputField maxGenerationField;
    public TMP_InputField populationCountField;
    public Slider simSpeedSlider;
    public Slider transferRatioSlider;
    public Slider mutateThresholdSlider;
    public Slider geneMutateOffsetSlider;
    public TextMeshProUGUI simSpeedFeedback;
    public TextMeshProUGUI transferRatioFeedback;
    public TextMeshProUGUI mutateThresholdFeedback;
    public TextMeshProUGUI geneMutateOffsetFeedback;

    //Members
    private bool simulationInProgress { get; set; } = false;
    private GeneticAlgorithm<float> algorithm;
    private GameObject[] objects;
    private AIController[] controllers;
    private AIFitness[] aiFitness;

    //Members - Loggign
    private readonly string fitnessFilename = "FitnessLog.csv";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string str = Application.persistentDataPath;
        Debug.Log(str);

        populationCountField.text = populationCount.ToString();
        maxGenerationField.text = maxGenerations.ToString();
        simSpeedSlider.value = simulationSpeed;
        transferRatioSlider.value = transferRatio;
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
        FileLogging.DeleteFile(fitnessFilename);
        algorithm = new GeneticAlgorithm<float>(populationCount, geneCount, GeneGenerator, OffsetMutation, transferRatio, tournamentSize, mutateThreshold);
        CreateNewSimulationObjects();
        simulationInProgress = true;
    }

    public void ResetSimulation()
    {
        DestroySimulationObjects();
        simulationInProgress = false;
    }

    public void UpdateSimulation() 
    {
        if (!simulationInProgress) return;
        if (populationCount == 0) return;
        if (algorithm.generation > maxGenerations) 
        {
            Debug.Log("Simulation Finished");
            ResetSimulation();
            return;
        }

        Time.timeScale = simSpeedSlider.value;

        int inactiveCounter = 0;
        foreach (GameObject car in objects)
        {
            if (!car.GetComponent<AIController>().isActive)
                inactiveCounter++;
        }

        if (inactiveCounter == populationCount)
        {
            //Assign each Induvidual's fitness with the evaluated fitness.
            for (int i = 0; i < populationCount; i++)
            {
                algorithm.population[i].fitness = aiFitness[i].EvaluateFitness();
            }

            if(logFitness)
                LogGenerationFitness();

            algorithm.Process();

            DestroySimulationObjects();

            CreateNewSimulationObjects();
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
        maxGenerations = int.Parse(maxGenerationField.text);
        populationCount = int.Parse(populationCountField.text);
        simulationSpeed = simSpeedSlider.value;
        transferRatio = Mathf.RoundToInt(transferRatioSlider.value);
        mutateThreshold = Mathf.RoundToInt(mutateThresholdSlider.value);
        geneMutateOffset = Mathf.RoundToInt(geneMutateOffsetSlider.value);

        simSpeedFeedback.text = Math.Round(simulationSpeed, 2).ToString();
        transferRatioFeedback.text = transferRatio.ToString() + "/100";
        mutateThresholdFeedback.text = mutateThreshold.ToString() + "/100";
        geneMutateOffsetFeedback.text = geneMutateOffset.ToString() + "/100";
    }

    private void LogGenerationFitness() 
    {
        string headerContent = "Generation, Best Fitness, Average Fitness, Fastest Time\n";
        FileLogging.CreateCSV(fitnessFilename, headerContent);


        //Temp
        float bestTime = float.MaxValue;
        for (int i = 0; i < populationCount; i++)
        {
            float time = aiFitness[i].FinishTime();
            if (time > 0f && time < bestTime) 
            {
                bestTime = aiFitness[i].FinishTime();
            }
        }
        if(bestTime == float.MaxValue) bestTime = 0f;

        string[] bodyContent =
        {
            String.Join(",", algorithm.generation.ToString(), algorithm.GetBestFitness().ToString(), algorithm.GetAverageFitness().ToString(), bestTime.ToString()),
        };

        FileLogging.AppendCSV(fitnessFilename, bodyContent);
    }

    //UI

    public void OnLogFitnessToggle(bool value) 
    {
        logFitness = value;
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
