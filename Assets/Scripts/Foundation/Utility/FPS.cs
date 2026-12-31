using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FPS : MonoBehaviour
{
    private Text fpsText;
    //fps更新周期
    private float fpsMeasurePeriod = 0.3f;
    private float fpsNextPeriod = 0;
    private int fpsAccumulator = 0;
    private int currentFps;

    // Use this for initialization
    void Start()
    { 
        fpsNextPeriod = Time.realtimeSinceStartup + fpsMeasurePeriod;
        fpsText = GetComponent<Text>();
        fpsText.raycastTarget = false;
    }
    // Update is called once per frame
    void Update()
    {
        fpsAccumulator++;
        if (Time.realtimeSinceStartup > fpsNextPeriod)
        {
            fpsNextPeriod = Time.realtimeSinceStartup + fpsMeasurePeriod;
            currentFps = (int)(fpsAccumulator / fpsMeasurePeriod);
            fpsText.text = "FPS:" + currentFps.ToString();
            fpsAccumulator = 0;
        }
    }
}