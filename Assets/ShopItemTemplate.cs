using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemTemplate : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Transform costPanel;
    [SerializeField] public Button purchaseButton;
    [SerializeField] private TextMeshProUGUI purchaseButtonText;

    // Reference to the template GameObject that's a child of costPanel
    [SerializeField] private GameObject resourceCostTemplate;

    private void OnValidate()
    {
        if (costPanel != null && resourceCostTemplate == null)
        {
            // Try to find the template if it's not assigned
            resourceCostTemplate = costPanel.Find("ResourceCostTemplate")?.gameObject;
        }
    }

    public void Setup(PurchasableBuilding building, bool canAfford)
    {
        // Basic info
        if (iconImage != null && building.icon != null)
            iconImage.sprite = building.icon;
        
        if (nameText != null)
            nameText.text = building.buildingName;
            
        if (descriptionText != null)
            descriptionText.text = building.description;

        // Clear existing cost displays except the template
        foreach (Transform child in costPanel)
        {
            if (child.gameObject != resourceCostTemplate)
                Destroy(child.gameObject);
        }

        // Hide the template
        resourceCostTemplate.SetActive(false);

        // Create cost displays for each resource
        foreach (var cost in building.cost)
        {
            GameObject costDisplay = Instantiate(resourceCostTemplate, costPanel);
            costDisplay.SetActive(true);
            
            // Get the Icon and Amount components
            var icon = costDisplay.transform.Find("Icon").GetComponent<Image>();
            var amount = costDisplay.transform.Find("Amount").GetComponent<TextMeshProUGUI>();
            
            // Set the icon and amount
            if (icon != null && cost.resourceType != null)
                icon.sprite = cost.resourceType.icon;
            
            if (amount != null)
                amount.text = cost.amount.ToString();
        }

        // Update purchase button
        if (purchaseButton != null)
        {
            purchaseButton.interactable = canAfford;
            if (purchaseButtonText != null)
                purchaseButtonText.text = canAfford ? "Purchase" : "Cannot Afford";
        }
    }
}