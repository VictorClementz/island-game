using UnityEngine;
public class DeathHandler : MonoBehaviour, IDeathHandler
{
    // CHANGE: Modified to use ResourceType instead of string
    public ResourceType resourceType;
    public int resourceAmount;

    public void OnDeath(GameObject killer)
    {
        if (killer != null)
        {
            Entity collector = killer.GetComponent<Entity>();
            if (collector != null)
            {
                collector.CollectResource(resourceType, resourceAmount);
                Debug.Log($"{resourceAmount} {resourceType.resourceName} collected by {killer.name}");
            }
        }
    }
}