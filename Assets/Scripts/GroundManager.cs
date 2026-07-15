using UnityEngine;
using System.Collections.Generic;

public class GroundManager : MonoBehaviour
{
    [Header("Ground")]
    public GameObject groundPrefab;

    public static GroundManager Instance;

    [Header("Obstacles")]
    public GameObject jumpObstaclePrefab;
    public GameObject slideObstaclePrefab;

    [Header("Forest Special")]
    public GameObject mustJumpObstaclePrefab;

    [Header("Potions")]
    public GameObject greenPotionPrefab;
    public GameObject yellowPotionPrefab;

    [Header("Decor / Objects")]
    public GameObject[] objectPrefabs;
    public float sideOffset = 6f;

    [Header("Ground Settings")]
    public int poolSize = 5;
    public float speed = 7f;
    public float groundLength = 20f;
    public float resetZ = -20f;

    private List<GameObject> chunks = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject chunk = CreateChunk(i * groundLength);
            chunks.Add(chunk);
        }
    }

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        foreach (GameObject chunk in chunks)
        {
            chunk.transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);

            if (chunk.transform.position.z <= resetZ)
            {
                float newZ = GetFarthestZ() + groundLength;
                chunk.transform.position = new Vector3(0, 0, newZ);

                RefreshChunk(chunk);
            }
        }
    }

    GameObject CreateChunk(float zPos)
    {
        GameObject chunk = new GameObject("GroundChunk");
        chunk.transform.position = new Vector3(0, 0, zPos);

        GameObject ground = Instantiate(groundPrefab, chunk.transform);
        ground.transform.localPosition = Vector3.zero;

        SpawnObstacle(chunk);
        SpawnPotion(chunk);
        SpawnObjects(chunk);

        return chunk;
    }

    void RefreshChunk(GameObject chunk)
    {
        List<GameObject> objectsToDelete = new List<GameObject>();

        foreach (Transform child in chunk.transform)
        {
            if (child != chunk.transform.GetChild(0))
            {
                objectsToDelete.Add(child.gameObject);
            }
        }

        foreach (GameObject obj in objectsToDelete)
        {
            Destroy(obj);
        }

        SpawnObstacle(chunk);
        SpawnPotion(chunk);
        SpawnObjects(chunk);
    }
    void SpawnObstacle(GameObject chunk)
    {
        float safeStartZ = 10f;

        int specialChance = Random.Range(0, 100);

        if (mustJumpObstaclePrefab != null && specialChance < 30)
        {
            GameObject obstacle = Instantiate(mustJumpObstaclePrefab, chunk.transform);

            obstacle.transform.localPosition =
                new Vector3(0f, 0f, safeStartZ);

            obstacle.tag = "Obstacle";
        }

        else if (slideObstaclePrefab != null && specialChance < 60)
        {
            GameObject obstacle = Instantiate(slideObstaclePrefab, chunk.transform);

            obstacle.transform.localPosition =
                new Vector3(0f, 0f, safeStartZ);

            obstacle.tag = "Obstacle";
        }

        else
        {
            int lane = Random.Range(0, 3);
            float xPos = (lane - 1) * 3f;

            if (jumpObstaclePrefab != null)
            {
                GameObject obstacle = Instantiate(jumpObstaclePrefab, chunk.transform);

                obstacle.transform.localPosition =
                    new Vector3(xPos, 0f, safeStartZ);

                obstacle.tag = "Obstacle";
            }
        }
    }
    void SpawnPotion(GameObject chunk)
    {
        int chance = Random.Range(0, 100);
        if (chance > 80) return;

        int lane = Random.Range(0, 3);
        float xPos = (lane - 1) * 3f;

        int potionType = Random.Range(0, 2);
        GameObject selectedPotionPrefab = (potionType == 0) ? greenPotionPrefab : yellowPotionPrefab;

        if (selectedPotionPrefab != null)
        {
            GameObject potion = Instantiate(selectedPotionPrefab, chunk.transform);
            potion.transform.localPosition = new Vector3(xPos, 1.2f, 4f);
            potion.tag = "Potion";
        }
    }

    void SpawnObjects(GameObject chunk)
    {
        if (objectPrefabs == null || objectPrefabs.Length == 0) return;

        int objectCount = 60;

        for (int i = 0; i < objectCount; i++)
        {
            float xPos = Random.Range(-50f, 50f);
            float zPos = Random.Range(-9f, 9f);

            if (xPos > -5f && xPos < 5f)
            {
                continue;
            }

            CreateDecorObject(chunk, xPos, zPos);
        }
    }

    void CreateDecorObject(GameObject chunk, float xPos, float zPos)
    {
        int randomIndex = Random.Range(0, objectPrefabs.Length);

        GameObject obj = Instantiate(objectPrefabs[randomIndex], chunk.transform);

        obj.transform.localPosition = new Vector3(
            xPos,
            0f,
            zPos
        );

        obj.transform.localRotation = Quaternion.Euler(
            0f,
            Random.Range(0f, 360f),
            0f
        );

        float randomScale = Random.Range(0.8f, 1.4f);
        obj.transform.localScale = new Vector3(randomScale, randomScale, randomScale);
    }

    float GetFarthestZ()
    {
        float maxZ = -100f;

        foreach (GameObject chunk in chunks)
        {
            if (chunk.transform.position.z > maxZ)
            {
                maxZ = chunk.transform.position.z;
            }
        }

        return maxZ;
    }
}