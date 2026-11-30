using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

public class AIController : MonoBehaviour
{
    //Config
    [Header("Ray Config")]
    public AIConfig rayConfig;
    private CarController carController;

    //Debug Drawing
    [Header("Debug Ray Drawing")]
    private bool drawRays;
    public LineRenderer[] lines;

    //Member
    public float[] genes { private get; set; }
    public bool isActive { get; private set; } = true;
    private float[] rayResults = new float[5];

    //Member - Stuck Detection
    private Vector3 lastCheckedPosition;
    private float stuckTimer = 0f;

    public void Destroy()
    {
        DestroyImmediate(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        carController = GetComponent<CarController>();
        lastCheckedPosition = transform.position;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (!isActive) return;
        if (genes.Length == 0) return;

        carController.SetThrottleInput(1f);
        carController.SetSteeringInput(0f);

        //AI Process
        ProcessRayInput();
        ProcessDescision();

        //Stuck Detection
        IsStuck();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SetActive(false);
    }

    private void ProcessRayInput() 
    {
        Vector3 rayStartPosition = transform.position;
        Vector3 objDirection = transform.up;
        for (int i = 0; i < rayConfig.rayAngles.Length; i++)
        {
            Vector3 rayDirection = Quaternion.Euler(0f, 0f, rayConfig.rayAngles[i]) * objDirection;
            RaycastHit2D hit = Physics2D.Raycast(rayStartPosition, rayDirection, rayConfig.rayDistances[i], rayConfig.trackLayer);
            rayResults[i] = hit ? hit.fraction : 1f;

            //Game Debug Draw
            if (drawRays)
            {
                Vector3 hitPosition = rayStartPosition + rayDirection * rayConfig.rayDistances[i];
                Color color = hit ? Color.green : Color.red;
                lines[i].SetPosition(0, rayStartPosition);
                lines[i].SetPosition(1, hitPosition);
                lines[i].startColor = color;
                lines[i].endColor = color;
            }
        }
    }

    private void ProcessDescision()
    {
        float lowestResult = float.MaxValue;
        int priorityIndex = 0;
        for(int i = 0; i < rayResults.Length; i++) 
        {
            if (rayResults[i] < lowestResult)
            {
                lowestResult = rayResults[i];
                priorityIndex = i;
            }
        }

        int index = (lowestResult >= 1f) ? 10 : priorityIndex * 2; //If not ray is active then manually select gene for open road.
        carController.SetThrottleInput(genes[index]);
        carController.SetSteeringInput(genes[index + 1]);
    }

    private void IsStuck()
    {
        stuckTimer += Time.deltaTime;

        if(stuckTimer > 2f) 
        {
            Vector3 currentPosiiton = transform.position;
            float distance =  Vector3.Distance(currentPosiiton, lastCheckedPosition);
            if (distance < 0.5f) SetActive(false);
            lastCheckedPosition = currentPosiiton;
            stuckTimer -= 2f;
        }
    }

    public void SetActive(bool activeIn) 
    {
        isActive = activeIn;
        if (!activeIn) //If state set to not active
        {
            //Stop Car Controller
            carController.SetThrottleInput(0f);
            carController.SetSteeringInput(0f);
            carController.StopBody();

            //Set sprite colour grey and disable debug rendering lines.
            GetComponent<SpriteRenderer>().color = Color.gray;
            for(int i = 0; i < lines.Length; i++)
                lines[i].enabled = false;
        }
    }

    public void SetDrawDebugRays(bool value) 
    {
        drawRays = value;
        foreach (LineRenderer line in lines) line.enabled = value;
    }
}
