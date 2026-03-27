using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;
using Unity.Collections;

public class VisionBlocker : MonoBehaviour
{
    public Slider FatigueSlider;
    public bool IsUsingPhone = false;
    public bool maxReached = false;
    public GameObject FatigueObject;
    private GameObject FatigueObjectInstance;
    private Slider FatigueSliderInstance;
    public ScoreCounter score;
    //public GameObject Vision;
    //private SpriteRenderer FrontVision;
    public GameObject LightObject;
    public UnityEngine.Rendering.Universal.Light2D MainLight;

    [Header("Vision Blocker")]
    public RectTransform blackPanel;   // <--schwarzes UI Panel 
    //private static float multiplier = 2; 
    public float maxPanelHeight = 1200f; // bild bedeckt den ganzen Bildschirm, wenn Fatigue voll ist (hier anpassen je nach Bildschirmgröße)

    void Start()
    {
        //InstantiateHazyBlurryVision();
        FatigueObjectInstance = Instantiate(FatigueObject);
        FatigueSliderInstance = FatigueObjectInstance.GetComponentInChildren<Slider>();
        FatigueSliderInstance.value = 0f;
        MainLight = LightObject.GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        FatigueMeterChange();

        blackPanel.anchoredPosition = new Vector2(0f, 0f);
        blackPanel.sizeDelta = new Vector2(750f, 0f);

        // Panel startet bei Höhe 0
        if (blackPanel != null)
            blackPanel.sizeDelta = new Vector2(blackPanel.sizeDelta.x, 0f);
    }

    void Update()
    {
        MaxedOutFatigueMeter();
        UpdateBlackPanel();  // <-- jeden Frame Panel updaten
    }

    // NEU: Panel nach unten schieben je nach Fatigue
    void UpdateBlackPanel()
    {
        if (blackPanel == null || FatigueSliderInstance == null) return;

        float Fatigue = FatigueSliderInstance.value;

        float targetHeight = Mathf.Lerp(0f, maxPanelHeight, Fatigue);
        float newHeight = Mathf.Lerp(blackPanel.sizeDelta.y, targetHeight, Time.deltaTime * 2f);

        blackPanel.sizeDelta = new Vector2(blackPanel.sizeDelta.x, newHeight);
    }

    void MaxedOutFatigueMeter()
    {
        if (FatigueSliderInstance != null && FatigueSliderInstance.value >= 1f)
        {
            Debug.Log("Game hypothetically over!");
            CancelInvoke();
            Destroy(FatigueObjectInstance);
            FatigueObject.SetActive(false);
            Debug.Log("Fatigue meter filled to maximum! Canceling future invokes!");
        }
    }

    void FatigueMeterLogic()
    {
        if (FatigueSliderInstance != null)
        {
            if (!IsUsingPhone)
            {
                FatigueSliderInstance.value += 0.036f; 
            }
            else FatigueSliderInstance.value -= 0.036f; 
        }
        if (FatigueSliderInstance.value >= 1f)
        {
            maxReached = true;
        }
        
    }

    void FatigueMeterChange()
    {
        InvokeRepeating(nameof(FatigueMeterLogic), 3.0f, 2.0f);
    }

    /*void InstantiateHazyBlurryVision()
    {
        FrontVision = Vision.GetComponentInChildren<SpriteRenderer>();
        FrontVision.color = new Color(0f, 0f, 0f, 0f);
    }*/

    /*void ChangeHazyBlurryVision()
    {
        FrontVision.color = new Color(0f, 0f, 0f, vision_value);
        vision_value += 0.065f;

        
    }*/

    /*void HazyBlurryVision()
    {
        InvokeRepeating(nameof(ChangeHazyBlurryVision), 3.0f, 2.0f);
    }*/

    public IEnumerator ChangeHazyBlurryVision()
    {
        while(true)
        {
            if (!IsUsingPhone)
            {
                if (MainLight.intensity <= 0.16f && MainLight.intensity >= 0.0f)
                {
                    MainLight.intensity -= 0.0075f;
                }
                else
                {
                    MainLight.intensity -= 0.05f;
                }
            }
            else
            {
                if (MainLight.intensity <= 0.16f && MainLight.intensity >= 0.0f)
                {
                    MainLight.intensity += 0.01f;
                }
                else
                {
                    MainLight.intensity += 0.07f;
                }
            }
            yield return new WaitForSeconds(2f);
        }
    }
}
