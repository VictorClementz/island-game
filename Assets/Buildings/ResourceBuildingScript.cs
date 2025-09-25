using UnityEngine;
using System.Collections.Generic;

public class ResourceBuildingScript : MonoBehaviour
{
    [Header("Settings")]
    public ResourceType resourceType;
    public float collectionRadius = 10f;
    public int maxWorkers = 3;
    public int maxResources = 10;
    public float spawnInterval = 5f;
    
    [Header("References")]
    public GameObject workerPrefab;
    public GameObject resourcePrefab;
    public Storage storage;
    
    private List<GameObject> activeWorkers = new List<GameObject>();
    private List<GameObject> activeResources = new List<GameObject>();
    private float nextSpawnTime;
    
    private void Start()
    {
        storage = GetComponent<Storage>();
        SpawnInitialWorkers();
        nextSpawnTime = Time.time + spawnInterval;
    }
    
    private void Update()
    {
        if (Time.time >= nextSpawnTime && activeResources.Count < maxResources)
        {
            SpawnResource();
            nextSpawnTime = Time.time + spawnInterval;
        }
        
        CleanupDestroyedResources();
    }
    
    private void SpawnInitialWorkers()
    {
        for (int i = 0; i < maxWorkers; i++)
        {
            Vector3 randomPos = Random.insideUnitSphere * collectionRadius;
            randomPos.y = 0;
            GameObject worker = Instantiate(workerPrefab, transform.position + randomPos, Quaternion.identity);
            worker.GetComponent<ResourceNPCScript>()?.Initialize(this);
            activeWorkers.Add(worker);
        }
    }
    
    private void SpawnResource()
    {
        Vector3 randomPos = Random.insideUnitSphere * collectionRadius;
        randomPos.y = -0.75f;
        GameObject resource = Instantiate(resourcePrefab, transform.position + randomPos, Quaternion.identity);
        
        // Set up resource properties
        var health = resource.GetComponent<Health>();
        var deathHandler = resource.GetComponent<DeathHandler>();
        if (deathHandler != null)
        {
            deathHandler.resourceType = resourceType;
            deathHandler.resourceAmount = 1;
        }
        
        activeResources.Add(resource);
    }
    
    private void CleanupDestroyedResources()
    {
        activeResources.RemoveAll(resource => resource == null);
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, collectionRadius);
    }
}