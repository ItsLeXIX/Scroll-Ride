using UnityEngine;
using UnityEngine.InputSystem;

public class PhoneFunctionality : MonoBehaviour
{
    public GameObject Phone;
    public InputActionReference usePhone;
    private int delay = 0;
    public VisionBlocker fatigueVisionMeter;
    private PhoneFunctionality phone;
    public Animator FKeyPressed;
    private int PhoneIsUsed = 0;
    //private UnityEngine.Rendering.Universal.Light2D MainLight;
    void Start()
    {
        StartCoroutine(fatigueVisionMeter.ChangeHazyBlurryVision());
    }

    bool PhoneUsageDelay()
    {
        if (delay > 0) return true;
        else return false;
    }

    void PhoneDelayInitiation() {
        if (delay <= 0) {
            CancelInvoke(nameof(PhoneDelayInitiation));
            return;
        }
        --delay;
        Debug.Log("Delay: " + delay);
    }

    void ChangePhoneDelay()
    {
        CancelInvoke(nameof(PhoneDelayInitiation));
        InvokeRepeating(nameof(PhoneDelayInitiation), 0f, 1.0000f);
    }
    
    void Update()
    {
        bool phoneIsPressed = usePhone.action.IsPressed();

        if (phoneIsPressed && !PhoneUsageDelay() && PhoneIsUsed == 0)
        {
            FKeyPressed.SetBool("FIsPressed", true);
            fatigueVisionMeter.IsUsingPhone = true;
            Phone.SetActive(true);
            PhoneIsUsed = 1;
            Debug.Log("Delay = 5");
        }
        else if (!phoneIsPressed && PhoneIsUsed == 1)
        {
            FKeyPressed.SetBool("FIsPressed", false);
            Phone.SetActive(false);
            fatigueVisionMeter.IsUsingPhone = false;
            PhoneIsUsed = 0;
            delay = 5;
            ChangePhoneDelay();
        }
        fatigueVisionMeter.ChangeHazyBlurryVision();
    }
}
