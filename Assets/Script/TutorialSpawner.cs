using System.Collections;
using UnityEngine;

public class TutorialSpawner : MonoBehaviour
{
    public GameObject prefabToSpawn;
    public float respawnDelay = 2.0f;
    public bool spawnOnStart = true;

    private GameObject currentInstance;
    private bool isRespawning = false;

    private void Start()
    {
        if (spawnOnStart)
        {
            Spawn();
        }
    }

    private void Update()
    {
        if (currentInstance == null && !isRespawning)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        yield return new WaitForSeconds(respawnDelay);
        Spawn();
        isRespawning = false;
    }

    private void Spawn()
    {
        if (prefabToSpawn == null) return;
        currentInstance = Instantiate(prefabToSpawn, transform.position, transform.rotation);
    }
}