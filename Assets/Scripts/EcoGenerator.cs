using UnityEngine;

public class EcoGenerator : MonoBehaviour
{
    [Header("Movimiento en esquinas")]
    public Transform[] cornerPoints;
    public float moveSpeed = 3f;

    int targetCorner;

    [Header("Spawn de ítems")]
    public GameObject[] vegetablePrefabs;
    public GameObject[] trashPrefabs;

    public float minSpawnTime = 0.5f;
    public float maxSpawnTime = 1.5f;

    [Range(0f, 1f)]
    public float trashChance = 0.3f;

    [Header("Vida de ítems")]
    public float itemLifetime = 5f;

    float nextSpawnTime = 0f;

    void Start()
    {
        if (cornerPoints.Length == 0) return;

        // Comenzar en una esquina aleatoria
        targetCorner = Random.Range(0, cornerPoints.Length);
        transform.position = cornerPoints[targetCorner].position;

        ChooseRandomCorner();   // siguiente destino
        ScheduleNextSpawn();
    }

    void Update()
    {
        if (cornerPoints.Length == 0) return;

        MoveToCorner();
        SpawnItems();
    }

    void MoveToCorner()
    {
        Transform target = cornerPoints[targetCorner];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            ChooseRandomCorner();
        }
    }

    void ChooseRandomCorner()
    {
        if (cornerPoints.Length <= 1) return;

        int newCorner;
        do
        {
            newCorner = Random.Range(0, cornerPoints.Length);
        } while (newCorner == targetCorner);

        targetCorner = newCorner;
    }

    void SpawnItems()
    {
        if (Time.time >= nextSpawnTime)
        {
            GameObject prefabToSpawn;

            bool spawnTrash = Random.value < trashChance;

            if (spawnTrash && trashPrefabs.Length > 0)
                prefabToSpawn = trashPrefabs[Random.Range(0, trashPrefabs.Length)];
            else
                prefabToSpawn = vegetablePrefabs[Random.Range(0, vegetablePrefabs.Length)];

            if (prefabToSpawn != null)
            {
                GameObject newItem = Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
                Destroy(newItem, itemLifetime);   // ⏱️ se destruye solo después de 5s
            }

            ScheduleNextSpawn();
        }
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTime = Time.time + Random.Range(minSpawnTime, maxSpawnTime);
    }
}
