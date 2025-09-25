using UnityEngine;

[CreateAssetMenu(fileName = "ResourceBuilding", menuName = "Buildings/ResourceBuilding")]
public class ResourceBuildingData : PurchasableBuilding
{
    public ResourceType collectedResource;
    public GameObject workerPrefab;
    public GameObject resourcePrefab;
    public int maxWorkers = 3;
    public float collectionRadius = 10f;
}
