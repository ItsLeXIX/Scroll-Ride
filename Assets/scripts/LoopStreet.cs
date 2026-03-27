using System.Collections.Generic;
using UnityEngine;

public class LoopStreet : MonoBehaviour
{
    public GameObject street;
    private float yAxis;
    public bool IsGeneratingRoad = false;
    private GameObject model;
    List<GameObject> road_models = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 1; i < 5; i++)
        {
            GenerateRoad();
        }
    }
    void GenerateRoad()
    {
        if (road_models.Count > 0) yAxis = road_models[road_models.Count - 1].transform.position.y + 10;
        Vector2 newPos = new Vector2(transform.position.x, yAxis);
        GameObject RoadModel = Instantiate(street, newPos, Quaternion.identity, transform);
        road_models.Add(RoadModel);
    }

    public void MoveRoad()
    {
        for (int i = 0; i < road_models.Count; i++)
        {
            model = road_models[i];
            model.transform.Translate(new Vector2(0, -1) * 20 * Time.deltaTime);
            if (model.transform.position.y < transform.position.y)
            {
                road_models.Remove(model);
                Destroy(model);
                GenerateRoad();
                IsGeneratingRoad = true;
            }
        }
    }
    public void StopRoad()
    {
        model.transform.Translate(new Vector2(0, 0));
    }
}
