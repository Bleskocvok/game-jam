using UnityEngine;

public class wordSpawnerScript : MonoBehaviour
{
    [Header("Meme Objects to Spawn")]
    public GameObject[] spawnList;

    public float wordSpawnRate = 2.0f;
    public int faceSpawnRateMin = 8;
    public int faceSpawnRateMax = 15;


    [SerializeField] private float xMinRange;
    [SerializeField] private float xMaxRange;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private GameObject kissyPrefab;
    [SerializeField] private GameObject facePrefab;
    [SerializeField] private float minDistaceToSpawn = 1.5f;
    private float timer;
    private int timerResetCount;

    void Start()
    {
        timer = wordSpawnRate;
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.Instance.IsPlaying())
            return;
        timer += Time.deltaTime;
        if (timer >= wordSpawnRate)
        {
            SpawnRandomObject();
            timer = 0;
            timerResetCount++;
        }

        if (timerResetCount > 0 && timerResetCount % Random.Range(faceSpawnRateMin, faceSpawnRateMax + 1) == 0)
        {
            SpawnKissy();
            Utility.Instance.DoActionAfter(Random.Range(4f, 7f), SpawnFace);
            timerResetCount = 0;
        }
    }

    void SpawnRandomObject()
    {
        if (spawnList.Length == 0) return;
        int randomIndex = Random.Range(0, spawnList.Length);
        float spawnPosXcoord= Random.Range(xMinRange,xMaxRange);

        Utility.Instance.CreateObject(spawnList[Random.Range(0, spawnList.Length)],
            transform, new Vector2(Random.Range(xMinRange, xMaxRange), 5.0f));
    }

    void SpawnFace()
    {
        float spawnPosXcoord = Random.Range(xMinRange, xMaxRange);
        Utility.Instance.CreateObject(facePrefab, transform, new Vector2(spawnPosXcoord, 5.0f));
    }

    void SpawnKissy()
    {
        float spawnPosXcoord = Random.Range(xMinRange, xMaxRange);
        Utility.Instance.CreateObject(kissyPrefab, transform, new Vector2(spawnPosXcoord, 5.0f));
    }

    void SpawnKissAndFace()
    {
        float spawnPosXcoord = Random.Range(xMinRange, xMaxRange);
        Instantiate(facePrefab, new Vector2(spawnPosXcoord, 5.0f), Quaternion.identity);
        float faceX = spawnPosXcoord;
        float kissX;
        do
        {
            kissX = Random.Range(xMinRange, xMaxRange);
        } while (Mathf.Abs(kissX - faceX) < minDistaceToSpawn);
        Instantiate(kissPrefab, new Vector2(kissX, 5.0f), Quaternion.identity);
    }

    public void ReSet()
    {
        foreach (Transform child in this.gameObject.transform)
        {
            Destroy(child.gameObject);
        }
    }
}
