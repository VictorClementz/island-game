using UnityEngine;

public class TransferItems : MonoBehaviour
{
    public Inventory inventory;

    private void Start()
    {
        inventory = GetComponent<Inventory>();
    }

    // CHANGE: Modified to use ResourceType instead of string
    public void DepositToStorage(Storage storage, ResourceType resourceType, int amount)
    {
        if (storage != null)
        {
            bool success = inventory.TransferResource(storage.inventory, resourceType, amount);
            if (success)
            {
                Debug.Log($"Deposited {amount} {resourceType.resourceName} into {storage.name}.");
            }
        }
        else
        {
            Debug.LogWarning("No storage to deposit into.");
        }
    }

    // CHANGE: Modified to use ResourceType instead of string
    public void WithdrawFromStorage(Storage storage, ResourceType resourceType, int amount)
    {
        if (storage != null)
        {
            bool success = storage.inventory.TransferResource(inventory, resourceType, amount);
            if (success)
            {
                Debug.Log($"Withdrew {amount} {resourceType.resourceName} from {storage.name}.");
            }
        }
        else
        {
            Debug.LogWarning("No storage to withdraw from.");
        }
    }
}
