using UnityEngine;

public class wordSpawnerScript : MonoBehaviour
{
    [Header("Meme Objects to Spawn")]
    public GameObject[] spawnList;

    public float spawnRate = 2.0f;
    [SerializeField] private float xMinRange;
    [SerializeField] private float xMaxRange;

    private float timer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


        timer += Time.deltaTime;
        if (timer >= spawnRate)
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
        Instantiate(spawnList[Random.Range(0, spawnList.Length)],
        new Vector2(Random.Range(xMinRange, xMaxRange), 5.0f),
        Quaternion.identity);
    }
}
