using UnityEngine;
using System.Collections.Generic;
using System;

public class MainBuilding : MonoBehaviour
{
    [Header("Configuration")]
    public MainBuildingLevel[] levels;
    public int currentLevel = 0;

    [Header("References")]
    [SerializeField] private Inventory playerInventory; // Can be assigned in inspector
    public string playerTag = "Player"; // Fallback to find player by tag

    // Events for UI updates
    public event Action<int> OnLevelChanged;
    public event Action<PurchasableBuilding> OnBuildingPurchased;

    private void Awake()
    {
        // Try to get inventory if not already assigned
        if (playerInventory == null)
        {
            // First try finding GameObject with "Player" tag
            GameObject player = GameObject.FindGameObjectWithTag(playerTag);
            if (player != null)
            {
                playerInventory = player.GetComponent<Inventory>();
            }

            // If still null, log an error
            if (playerInventory == null)
            {
                Debug.LogError("MainBuilding: Could not find player Inventory! Please assign it in the inspector or ensure player has the correct tag.", this);
            }
        }
    }

    private void Start()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("MainBuilding: No levels assigned!", this);
            return;
        }

       // UpdateVisuals();
    }

    // Upgrade system
    public bool CanUpgrade()
    {
        if (playerInventory == null) return false;
        if (currentLevel >= levels.Length - 1) return false;
        
        MainBuildingLevel nextLevel = levels[currentLevel + 1];
        foreach (var cost in nextLevel.upgradeCost)
        {
            if (!playerInventory.HasResource(cost.resourceType, cost.amount))
                return false;
        }
        return true;
    }

    public void TryUpgrade()
    {
        if (!CanUpgrade() || playerInventory == null) return;

        MainBuildingLevel nextLevel = levels[currentLevel + 1];
        
        // Consume resources
        foreach (var cost in nextLevel.upgradeCost)
        {
            playerInventory.RemoveResource(cost.resourceType, cost.amount);
        }

        // Upgrade
        currentLevel++;
       // UpdateVisuals();
        OnLevelChanged?.Invoke(currentLevel);
    }

    // Shop system
    public PurchasableBuilding[] GetAvailableBuildings()
    {
        if (currentLevel >= 0 && currentLevel < levels.Length)
        {
            return levels[currentLevel].availableBuildings;
        }
        return new PurchasableBuilding[0];
    }

    public bool CanPurchaseBuilding(PurchasableBuilding building)
    {
        if (playerInventory == null || building == null) return false;

        // Check if player has enough resources
        foreach (var cost in building.cost)
        {
            Debug.Log($"Building: {building.buildingName}, Has Resources: {playerInventory.HasResource(building.cost[0].resourceType, building.cost[0].amount)}, Level Check: {building.requiredMainBuildingLevel <= currentLevel}");
            if (!playerInventory.HasResource(cost.resourceType, cost.amount))
                return false;
        }
        
        // Check if building is available at current level
        return building.requiredMainBuildingLevel <= currentLevel;
    }

    public void TryPurchaseBuilding(PurchasableBuilding building, Vector3 position)
    {
        if (!CanPurchaseBuilding(building) || playerInventory == null) return;

        // Consume resources
        foreach (var cost in building.cost)
        {
            playerInventory.RemoveResource(cost.resourceType, cost.amount);
        }

        // Spawn building
        GameObject newBuilding = Instantiate(building.buildingPrefab, position, Quaternion.identity);
        OnBuildingPurchased?.Invoke(building);
    }

    private void UpdateVisuals()
    {
        if (currentLevel < 0 || currentLevel >= levels.Length) return;

        // Clear existing visuals
        foreach (Transform child in transform)
        {
            if (child.CompareTag("BuildingVisual"))
                Destroy(child.gameObject);
        }

        // Spawn new visuals
        if (levels[currentLevel].buildingVisuals != null)
        {
            GameObject visuals = Instantiate(levels[currentLevel].buildingVisuals, transform);
            visuals.tag = "BuildingVisual";
        }
    }

    // Helper method to get upgrade costs for UI
    public ResourceCost[] GetNextLevelCosts()
    {
        if (currentLevel >= levels.Length - 1) return null;
        return levels[currentLevel + 1].upgradeCost;
    }

    // Public method to set player inventory reference
    public void SetPlayerInventory(Inventory inventory)
    {
        playerInventory = inventory;
    }
}