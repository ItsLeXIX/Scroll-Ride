using UnityEngine;
using System;
using System.Collections;

using UnityEngine.UI;

public class FatigueMeter : MonoBehaviour
{
    public Slider FatigueSlider;
    public GameObject FatigueObject;
    private GameObject FatigueObjectInstance; //Optional safety precaution
    private Slider FatigueSliderInstance;
    public GameObject Vision;
    private SpriteRenderer FrontVision;
    public GameObject LightObject;
    private UnityEngine.Rendering.Universal.Light2D MainLight;
    private float vision_value = 0f;
    void Start()
    {
        InstantiateHazyBlurryVision();
        FatigueObjectInstance = Instantiate(FatigueObject); //Create copy
        //FatigueInstance = Instantiate(FatigueObject);
        FatigueSliderInstance = FatigueObjectInstance.GetComponentInChildren<Slider>();   
        FatigueSliderInstance.value = 0f;
        MainLight = LightObject.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        FatigueMeterChange();
        HazyBlurryVision();

    }
    void Update()
    {
        MaxedOutFatigueMeter(); //Check each frame when the Fatigue slider is at its max.
    }
    void MaxedOutFatigueMeter()
    {
        if (FatigueSliderInstance != null && FatigueSliderInstance.value >= 1f)
        {
            Debug.Log("Game hypothetically over!");
            CancelInvoke();
            Destroy(FatigueObjectInstance); //Destroy slider to reduce overhead with Update()
            FatigueObject.SetActive(false); // Make the object invisible
            Debug.Log("Fatigue meter filled to maximum! Canceling future invokes!");
        }
    }
    void FatigueMeterLogic()
    {
        if (FatigueSliderInstance != null) FatigueSliderInstance.value += 0.036f;
    }

    void FatigueMeterChange()
    {
        InvokeRepeating(nameof(FatigueMeterLogic), 3.0f, 2.0f); //Invoke slider value incrementing every 2 seconds after a 3 second wait
    }

    void InstantiateHazyBlurryVision()
    {
        FrontVision = Vision.GetComponentInChildren<SpriteRenderer>();
        FrontVision.color = new Color(0f,0f,0f,0f);
    }

    void ChangeHazyBlurryVision()
    {
        FrontVision.color = new Color(0f,0f,0f,vision_value);
        vision_value+=0.065f;
        
        if (MainLight.intensity <= 0.16f && MainLight.intensity >= 0.0f)  {
            MainLight.intensity -= 0.0075f;
            return;
        } else {
            MainLight.intensity-=0.05f;
            return;
        }
    }

    void HazyBlurryVision()
    {
        InvokeRepeating(nameof(ChangeHazyBlurryVision), 3.0f, 2.0f);
    }
}
