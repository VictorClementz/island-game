using UnityEngine;

public class Entity : MonoBehaviour
{
    public Inventory inventory;

    // CHANGE: Modified to use ResourceType instead of string
    public void CollectResource(ResourceType resourceType, int amount)
    {
        inventory.AddResource(resourceType, amount);
        Debug.Log($"Collected {amount} of {resourceType.resourceName}");
    }
}
