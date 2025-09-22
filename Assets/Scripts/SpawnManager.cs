using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject spearPrefab;
    private static float startSpearDelay = 2.0f;
    private static float spawnSpearInterval = 1.5f;
    private static Vector3[] spawnPositions;
    private static Quaternion[] spawnRotations;
    public int levelIndex;

    private static Vector3[] spawnPositionsLevel1 = {
        new Vector3(5.5f, 2.0f, 61.75f),
        new Vector3(5.5f, 2.0f, 62.25f),
        new Vector3(-4f, 0.5f, 45f),
        new Vector3(-3f, 0.5f, 45f),
        new Vector3(-3f, 0.5f, 45f),
        new Vector3(-2f, 0.5f, 45f),
        new Vector3(-1f, 0.5f, 45f),
        new Vector3(0f, 0.5f, 45f),
        new Vector3(1f, 0.5f, 45f),
        new Vector3(2f, 0.5f, 45f),
        new Vector3(3f, 0.5f, 45f)
    };

    private static Vector3[] spawnPositionsLevel2 = {
        new Vector3(-4f, 0.5f, 40f),
        new Vector3(-3f, 0.5f, 40f),
        new Vector3(-3f, 0.5f, 40f),
        new Vector3(-2f, 0.5f, 40f),
        new Vector3(-1f, 0.5f, 40f),
        new Vector3(0f, 0.5f, 40f),
        new Vector3(1f, 0.5f, 40f),
        new Vector3(2f, 0.5f, 40f),
        new Vector3(3f, 0.5f, 40f)
    };

    private static Quaternion[] spawnRotationsLevel1 = {
        Quaternion.Euler(0, -30, 90),
        Quaternion.Euler(0, -30, 90),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0)
    };

    private static Quaternion[] spawnRotationsLevel2 = {
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0),
        Quaternion.Euler(0, 0, 0)
    };

    void Start()
    {
        if (levelIndex == 1)
        {
            spawnPositions = spawnPositionsLevel1;
            spawnRotations = spawnRotationsLevel1;
        }
        else if (levelIndex == 2)
        {
            spawnPositions = spawnPositionsLevel2;
            spawnRotations = spawnRotationsLevel2;
        }
        
        InvokeRepeating("SpawnSpear", startSpearDelay, spawnSpearInterval);
    }

    void SpawnSpear()
    {
        for (int i = 0; i < spawnPositions.Length; i++)
        {
            Instantiate(spearPrefab, spawnPositions[i], spawnRotations[i]);
        }
    }
}
