using UnityEngine;

public class wordSpawnerScript : MonoBehaviour
{
    [Header("Meme Objects to Spawn")]
    public GameObject[] spawnList;

    public float spawnRate = 2.0f;
    [SerializeField] private float xMinRange;
    [SerializeField] private float xMaxRange;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private GameObject facePrefab;
    [SerializeField] private float minDistaceToSpawn = 1.5f;
    private float timer;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate && GameManager.Instance.IsPlaying())
        {
            SpawnRandomObject();
            timer = 0;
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
