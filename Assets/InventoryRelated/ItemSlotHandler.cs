using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.EventSystems;

// Component for handling clicks on item slots
public class ItemSlotHandler : MonoBehaviour, IPointerClickHandler
{
    public ResourceType resourceType;
    public int amount;
    public bool isPlayerSlot;
    private InventoryUIManager inventoryManager;

    public void Initialize(ResourceType type, int itemAmount, bool isPlayer, InventoryUIManager manager)
    {
        resourceType = type;
        amount = itemAmount;
        isPlayerSlot = isPlayer;
        inventoryManager = manager;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            // Transfer default amount (could be modified for shop usage)
            inventoryManager.HandleItemTransfer(resourceType, 1, isPlayerSlot);
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            // Transfer 5 items (or could open a context menu)
            inventoryManager.HandleItemTransfer(resourceType, 5, isPlayerSlot);
        }
    }
}