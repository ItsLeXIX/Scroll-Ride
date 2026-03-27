using UnityEngine;
using TMPro;
using Unity.Collections;
using System.Collections.Generic;
using System.Collections;

public class ScoreCounter : MonoBehaviour
{
    public TextMeshProUGUI scoreCounterText;
    public uint counter = 0;
    public int energyCount = 0;
    public int energyUsed = 0;
    public bool carStopped = false;
    public List<GameObject> Energy_icons = new List<GameObject>();
    public GameObject EnergyComposition;
    public BiomeManager biomeManager;
    public VisionBlocker visionBlocker;

    void Start()
    {
        
        scoreCounterText.text = "Score: " + counter;
        StartCoroutine(UpdateCounter());
        StartCoroutine(ReceiveBrake());
        //StartCoroutine(ReceiveBrake());
        for (int i = 0; i < EnergyComposition.transform.childCount; i++)
        {
            Energy_icons.Add(EnergyComposition.transform.GetChild(i).gameObject);
        }
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator UpdateCounter()
    {
        while (true)
        {
            if (visionBlocker.maxReached) {
                biomeManager.scrollSpeed=0;
                yield return null;
            }
            else if (visionBlocker.maxReached == false)
            {
                if (carStopped)
                {
                    //Debug.Log("Car is stopped");
                    biomeManager.scrollSpeed = 0;
                    #if UNITY_EDITOR
                    UnityEditor.EditorUtility.SetDirty(biomeManager);
                    #endif
                    yield return null; // Wait until next frame
                }
                else
                {
                    ++counter;
                    scoreCounterText.text = "Score: " + counter;
                    Debug.Log("Car is moving");
                    biomeManager.scrollSpeed = 20f;
                    #if UNITY_EDITOR
                    UnityEditor.EditorUtility.SetDirty(biomeManager);
                    #endif
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }
    }
    public IEnumerator ReceiveBrake() { 
        uint lastTriggered = 0; 
        while(true) 
        { 
            if (counter >= 100 && counter % 100 == 0 && counter != lastTriggered) { 
                Debug.Log("Brake unlocked!"); 
                if (energyCount >= 3) 
                { 
                    Debug.Log("Maximum amount of brakes reached!"); 
                    yield return null;
                } 
                else { 
                    Energy_icons[energyCount].SetActive(true); 
                    energyCount++; } 
                    lastTriggered = counter; 
                } 
            yield return null; 
        } 
    }
}
