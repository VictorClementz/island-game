using UnityEngine;
public class Storage : MonoBehaviour
{
    public Inventory inventory;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        if (inventory == null)
        {
            inventory = gameObject.AddComponent<Inventory>();
        }
    }

    public void PrintStorageContents()
    {
        Debug.Log($"Contents of {name} Storage:");
        inventory.PrintInventory();
    }

    // Remove ShowInventory method as we'll handle this from the PlayerScript
}