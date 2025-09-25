using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InventoryUIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject playerInventoryPanel;
    public GameObject storageInventoryPanel;
    public Transform playerItemsContainer;
    public Transform storageItemsContainer;
    public GameObject itemSlotPrefab;

    [Header("Settings")]
    public int gridColumns = 4;
    public float slotSize = 80f;
    public float spacing = 10f;

    private Inventory playerInventory;
    private Inventory currentStorageInventory;
    private Dictionary<ResourceType, GameObject> playerItemSlots = new Dictionary<ResourceType, GameObject>();
    private Dictionary<ResourceType, GameObject> storageItemSlots = new Dictionary<ResourceType, GameObject>();

    public void Initialize(Inventory inventory)
    {
        playerInventory = inventory;
        
        // Subscribe to player inventory events
        playerInventory.OnResourceChanged += (rt, amount) => UpdateItemSlot(rt, amount, true);
        playerInventory.OnResourceAdded += (rt) => AddItemSlot(rt, true);
        playerInventory.OnResourceRemoved += (rt) => RemoveItemSlot(rt, true);

        // Make sure both panels are hidden at start
        if (playerInventoryPanel != null)
            playerInventoryPanel.SetActive(false);
        if (storageInventoryPanel != null)
            storageInventoryPanel.SetActive(false);
    }

    public void ToggleInventory()
    {
        playerInventoryPanel.SetActive(!playerInventoryPanel.activeSelf);
        if (playerInventoryPanel.activeSelf)
        {
            RefreshUI(true);
        }
    }

    public void OpenStorageInventory(Inventory storageInventory)
    {
        currentStorageInventory = storageInventory;
        
        // Subscribe to storage inventory events
        currentStorageInventory.OnResourceChanged += (rt, amount) => UpdateItemSlot(rt, amount, false);
        currentStorageInventory.OnResourceAdded += (rt) => AddItemSlot(rt, false);
        currentStorageInventory.OnResourceRemoved += (rt) => RemoveItemSlot(rt, false);
        
        playerInventoryPanel.SetActive(true);
        storageInventoryPanel.SetActive(true);
        
        RefreshUI(true);  // Refresh player inventory
        RefreshUI(false); // Refresh storage inventory
    }

    public void CloseStorageInventory()
    {
        if (currentStorageInventory != null)
        {
            // Unsubscribe from storage inventory events
            currentStorageInventory.OnResourceChanged -= (rt, amount) => UpdateItemSlot(rt, amount, false);
            currentStorageInventory.OnResourceAdded -= (rt) => AddItemSlot(rt, false);
            currentStorageInventory.OnResourceRemoved -= (rt) => RemoveItemSlot(rt, false);
            
            currentStorageInventory = null;
        }
        
        storageInventoryPanel.SetActive(false);
    }

    public void HandleItemTransfer(ResourceType resourceType, int amount, bool fromPlayer)
    {
        if (fromPlayer)
        {
            // Transfer from player to storage
            if (playerInventory.HasResource(resourceType, amount))
            {
                playerInventory.TransferResource(currentStorageInventory, resourceType, amount);
                Debug.Log($"Transferred {amount} {resourceType.resourceName} to storage");
            }
            else
            {
                Debug.Log($"Not enough {resourceType.resourceName}");
            }
        }
        else
        {
            // Transfer from storage to player
            if (currentStorageInventory.HasResource(resourceType, amount))
            {
                currentStorageInventory.TransferResource(playerInventory, resourceType, amount);
                Debug.Log($"Transferred {amount} {resourceType.resourceName} to player");
            }
            else
            {
                Debug.Log($"Not enough {resourceType.resourceName} in storage");
            }
        }
    }

    private void RefreshUI(bool isPlayer)
    {
        Transform container = isPlayer ? playerItemsContainer : storageItemsContainer;
        Dictionary<ResourceType, GameObject> slots = isPlayer ? playerItemSlots : storageItemSlots;
        Inventory inventory = isPlayer ? playerInventory : currentStorageInventory;

        if (container == null || inventory == null) return;

        // Clear existing slots
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
        slots.Clear();

        // Rebuild all slots
        var resources = inventory.GetAllResourcesInternal();
        foreach (var resource in resources)
        {
            AddItemSlot(resource.Key, isPlayer);
            UpdateItemSlot(resource.Key, resource.Value, isPlayer);
        }
    }

    private void AddItemSlot(ResourceType resourceType, bool isPlayer)
    {
        Dictionary<ResourceType, GameObject> slots = isPlayer ? playerItemSlots : storageItemSlots;
        Transform container = isPlayer ? playerItemsContainer : storageItemsContainer;

        if (!slots.ContainsKey(resourceType) && container != null)
        {
            GameObject newSlot = Instantiate(itemSlotPrefab, container);
            
            // Setup click handler
            var slotHandler = newSlot.AddComponent<ItemSlotHandler>();
            slotHandler.Initialize(resourceType, 0, isPlayer, this);

            // Set up visuals
            Image iconImage = newSlot.transform.Find("Icon")?.GetComponent<Image>();
            if (iconImage != null && resourceType.icon != null)
            {
                iconImage.sprite = resourceType.icon;
            }

            TextMeshProUGUI nameText = newSlot.transform.Find("Name")?.GetComponent<TextMeshProUGUI>();
            if (nameText != null)
            {
                nameText.text = resourceType.resourceName;
            }

            slots.Add(resourceType, newSlot);
            UpdateGridLayout(isPlayer);
        }
    }

    private void UpdateItemSlot(ResourceType resourceType, int amount, bool isPlayer)
    {
        Dictionary<ResourceType, GameObject> slots = isPlayer ? playerItemSlots : storageItemSlots;
        
        if (slots.TryGetValue(resourceType, out GameObject slot))
        {
            TextMeshProUGUI amountText = slot.transform.Find("Amount")?.GetComponent<TextMeshProUGUI>();
            if (amountText != null)
            {
                amountText.text = amount.ToString();
            }

            var slotHandler = slot.GetComponent<ItemSlotHandler>();
            if (slotHandler != null)
            {
                slotHandler.amount = amount;
            }
        }
    }

    private void RemoveItemSlot(ResourceType resourceType, bool isPlayer)
    {
        Dictionary<ResourceType, GameObject> slots = isPlayer ? playerItemSlots : storageItemSlots;
        
        if (slots.TryGetValue(resourceType, out GameObject slot))
        {
            Destroy(slot);
            slots.Remove(resourceType);
            UpdateGridLayout(isPlayer);
        }
    }

    private void UpdateGridLayout(bool isPlayer)
    {
        Transform container = isPlayer ? playerItemsContainer : storageItemsContainer;
        GridLayoutGroup grid = container.GetComponent<GridLayoutGroup>();
        
        if (grid != null)
        {
            grid.cellSize = new Vector2(slotSize, slotSize);
            grid.spacing = new Vector2(spacing, spacing);
            grid.constraintCount = gridColumns;
        }
    }
}