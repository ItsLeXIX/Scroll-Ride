using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Collections;
using System.Collections;

public class playerCarController : MonoBehaviour
{
    public float carTurnSpeed = 5f;
    public InputActionReference brake;
    public LoopStreet StreetScript;
    public ScoreCounter brakes;

    public InputActionReference move;

    Rigidbody2D rd;
    float turnInput = 0f;
    void Start()
    {
        StartCoroutine(BrakeCar());
        rd = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = move.action.ReadValue<Vector2>();
        turnInput = input.x; // nur links/rechts
    }

    private void FixedUpdate()
    {
        rd.MovePosition(rd.position + new Vector2(turnInput, 0)* carTurnSpeed * Time.fixedDeltaTime);
    }

    public IEnumerator BrakeCar()
    {
        int lastCount = 0;
        while (true)
        {
            if (brake.action.IsPressed() == false && brakes.carStopped)
            {
                brakes.energyCount--;
                yield return null;
            }
            if (brake.action.IsPressed() && brakes.energyCount > 0)
            {
                StreetScript.StopRoad();
                brakes.carStopped = true;
                
                int index = brakes.energyCount - 1;
                brakes.Energy_icons[index].SetActive(false);
                yield return null;
            } 
            else
            {
                brakes.carStopped = false;
                StreetScript.MoveRoad();
            }
            yield return null;
        }
    }
}
