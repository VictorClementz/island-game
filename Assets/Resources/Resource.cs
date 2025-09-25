using UnityEngine;
//
public class Resource : MonoBehaviour
{
//        public string resourceType; // E.g., "Wood", "Stone"
//        public int baseAmount = 10; // Default resource amount
//        private int currentAmount;  // Current amount (modifiable at runtime)
//
//        private void Start()
//        {
//            currentAmount = baseAmount; // Initialize the resource amount
//        }
//
//        public void SetResourceAmount(int newAmount)
//        {
//            currentAmount = newAmount;
//            Debug.Log($"{resourceType} amount updated to {currentAmount}");
//        }
//
//        public void HarvestResource(Inventory collectorInventory)
//        {
//            if (collectorInventory == null) return;
//
//            collectorInventory.AddResource(resourceType, currentAmount);
//
//
//            Destroy(gameObject);
//        }
//
//        public static void UpdateResourceAmountForType(string targetType, int newAmount)
//        {
//            Resource[] allResources = FindObjectsOfType<Resource>();
//
//            foreach (Resource resource in allResources)
//            {
//                if (resource.resourceType == targetType)
//                {
//                    resource.SetResourceAmount(newAmount);
//                }
//            }
//
//            Debug.Log($"Updated all '{targetType}' resources to {newAmount}");
//        }
}
//