using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public enum BiomeType { Grass, Forest, Highway }

[System.Serializable]
public class Biome
{
    public BiomeType type;
    public Color backgroundColor;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
}

public class BiomeManager : MonoBehaviour
{
    [Header("Biomes")]
    public Biome[] biomes;

    [Header("Settings")]
    public float minBiomeLength = 8f;
    public float maxBiomeLength = 20f;
    public float spawnInterval = 3f;
    public float sideOffset = 8f;
    public float scrollSpeed = 20f;
    public float SCROLL_SPEED;


    [Header("References")]
    public Camera mainCamera;
    public Transform carTransform;
    public float colorLerpSpeed = 2f;

    [Header("Lighting")]
    public Light2D globalLight;

    private Biome currentBiome;
    private Color targetColor;
    private float nextBiomeTimer;
    private float nextSpawnTimer;
    private bool biomeSingleSpawned = false;
    private List<GameObject> activeObjects = new List<GameObject>();

    void Start()
    {
        // optional automatisch finden
        if (globalLight == null)
            globalLight = FindObjectOfType<Light2D>();

        currentBiome = biomes[0];
        targetColor = currentBiome.backgroundColor;

        // direkt setzen
        mainCamera.backgroundColor = targetColor;

        
        if (globalLight != null)
        {
            globalLight.color = Color.white;
        }

        nextBiomeTimer = Random.Range(minBiomeLength, maxBiomeLength);
        nextSpawnTimer = spawnInterval;
        SCROLL_SPEED = scrollSpeed;
    }

    void Update()
    {
        nextBiomeTimer -= Time.deltaTime;
        nextSpawnTimer -= Time.deltaTime;

        if (nextBiomeTimer <= 0f)
            PickRandomBiome();

        if (nextSpawnTimer <= 0f)
        {
            SpawnSideObjects();
            nextSpawnTimer = spawnInterval;
        }

        // 🎨 Smooth Background ONLY (kein Light!)
        mainCamera.backgroundColor = Color.Lerp(
            mainCamera.backgroundColor,
            targetColor,
            Time.deltaTime * colorLerpSpeed
        );

        ScrollAndCleanup();
    }

    void PickRandomBiome()
    {
        Biome newBiome;
        do
        {
            newBiome = biomes[Random.Range(0, biomes.Length)];
        } while (biomes.Length > 1 && newBiome.type == currentBiome?.type);

        currentBiome = newBiome;
        targetColor = currentBiome.backgroundColor;
        nextBiomeTimer = Random.Range(minBiomeLength, maxBiomeLength);
        biomeSingleSpawned = false;

        Debug.Log("Biome: " + currentBiome.type);
    }

    void SpawnSideObjects()
    {
        if (currentBiome.leftSprites.Length == 0) return;

        float spawnY = carTransform.position.y + 12f + Random.Range(-1f, 1f);

        // einmaliges Objekt
        if (!biomeSingleSpawned)
        {
            SpawnOne(-sideOffset, spawnY, currentBiome.leftSprites[0]);

            Sprite rightSingle = currentBiome.rightSprites.Length > 0
                ? currentBiome.rightSprites[0]
                : currentBiome.leftSprites[0];

            SpawnOne(sideOffset, spawnY, rightSingle);

            biomeSingleSpawned = true;
        }

        // random Objekte
        if (currentBiome.leftSprites.Length > 1)
        {
            int countL = Random.Range(2, 5);
            for (int i = 0; i < countL; i++)
            {
                float xL = -sideOffset - Random.Range(0f, 4f);
                float yL = spawnY + i * 1.5f;
                int idx = Random.Range(1, currentBiome.leftSprites.Length);
                SpawnOne(xL, yL, currentBiome.leftSprites[idx]);
            }

            int countR = Random.Range(2, 5);
            for (int i = 0; i < countR; i++)
            {
                float xR = sideOffset + Random.Range(0f, 4f);
                float yR = spawnY + i * 1.5f;

                Sprite[] pool = currentBiome.rightSprites.Length > 1
                    ? currentBiome.rightSprites
                    : currentBiome.leftSprites;

                int idx = Random.Range(1, pool.Length);
                SpawnOne(xR, yR, pool[idx]);
            }
        }
    }


    void SpawnOne(float x, float y, Sprite sprite)
    {
        GameObject obj = new GameObject("SideObj");
        obj.transform.position = new Vector3(x, y, 0);

        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        activeObjects.Add(obj);
    }

    void ScrollAndCleanup()
    {
        for (int i = activeObjects.Count - 1; i >= 0; i--)
        {
            if (activeObjects[i] == null)
            {
                activeObjects.RemoveAt(i);
                continue;
            }

            activeObjects[i].transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime);

            if (activeObjects[i].transform.position.y < carTransform.position.y - 15f)
            {
                Destroy(activeObjects[i]);
                activeObjects.RemoveAt(i);
            }
        }
    }
}