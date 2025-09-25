using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class Inventory : MonoBehaviour
{
    // CHANGE: Replace Dictionary<string, int> with Dictionary<ResourceType, int>
    private Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();
    
    // NEW: Events for inventory changes
    public event Action<ResourceType, int> OnResourceChanged;
    public event Action<ResourceType> OnResourceAdded;
    public event Action<ResourceType> OnResourceRemoved;
    
    // NEW: Optional inventory constraints
    [SerializeField] private bool hasCapacityLimit = false;
    [SerializeField] private int maximumCapacity = 100;
    private int currentCapacity = 0;

  
    public void AddResource(ResourceType resourceType, int amount)
    {
        if (resourceType == null) return;
        
        // Check capacity limit if enabled
        if (hasCapacityLimit && currentCapacity + amount > maximumCapacity)
        {
            Debug.LogWarning($"Cannot add {amount} {resourceType.resourceName}: Inventory full");
            return;
        }

        if (resources.ContainsKey(resourceType))
        {
            resources[resourceType] += amount;
        }
        else
        {
            resources[resourceType] = amount;
            OnResourceAdded?.Invoke(resourceType);
        }
        
        currentCapacity += amount;
        OnResourceChanged?.Invoke(resourceType, resources[resourceType]);
    }

   
    public int GetResourceAmount(ResourceType resourceType)
    {
        return resources.ContainsKey(resourceType) ? resources[resourceType] : 0;
    }

   
    public bool HasResource(ResourceType resourceType, int amount)
    {
        return GetResourceAmount(resourceType) >= amount;
    }

    
    public bool TransferResource(Inventory targetInventory, ResourceType resourceType, int amount)
    {
        if (HasResource(resourceType, amount))
        {
            // Check if target inventory has capacity
            if (targetInventory.hasCapacityLimit && 
                targetInventory.currentCapacity + amount > targetInventory.maximumCapacity)
            {
                Debug.LogWarning($"Target inventory cannot accept {amount} {resourceType.resourceName}: Full");
                return false;
            }

            RemoveResource(resourceType, amount);
            targetInventory.AddResource(resourceType, amount);
//            Debug.Log($"Transferred {amount} {resourceType.resourceName} to {targetInventory.name}.");
            return true;
        }
        else
        {
            Debug.LogWarning($"Not enough {resourceType.resourceName} to transfer.");
            return false;
        }
    }

        public void RemoveResource(ResourceType resourceType, int amount)
{
    if (HasResource(resourceType, amount))
    {
        // First check if the key exists
        if (resources.ContainsKey(resourceType))
        {
            resources[resourceType] -= amount;
            currentCapacity -= amount;
            
            // If amount reaches 0, remove from dictionary BEFORE invoking events
            if (resources[resourceType] <= 0)
            {
                resources.Remove(resourceType);
                OnResourceRemoved?.Invoke(resourceType);
            }
            
            // Only invoke changed event if the resource still exists
            if (resources.ContainsKey(resourceType))
            {
                OnResourceChanged?.Invoke(resourceType, resources[resourceType]);
            }
        }
    }
    else
    {
        Debug.LogWarning($"Not enough {resourceType.resourceName} to remove.");
    }
}

    // NEW: Method to check if can add resources
    public bool CanAddResource(ResourceType resourceType, int amount)
    {
        if (!hasCapacityLimit) return true;
        return currentCapacity + amount <= maximumCapacity;
    }

    public void PrintInventory()
    {
        Debug.Log($"Inventory contents (Capacity: {currentCapacity}/{maximumCapacity}):");
        foreach (var resource in resources)
        {
            Debug.Log($"Resource: {resource.Key.resourceName}, Amount: {resource.Value}");
        }
    }

    public Dictionary<ResourceType, int> GetAllResourcesInternal()
{
    return new Dictionary<ResourceType, int>(resources);
}

}
