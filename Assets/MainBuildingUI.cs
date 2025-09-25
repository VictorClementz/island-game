using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainBuildingUI : MonoBehaviour
{
    [Header("Panel References")]
    public CanvasGroup mainPanel;
    public Button closeButton;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI upgradeRequirementsText;
    public Button upgradeButton;
    public Transform shopContainer;
    
    [Header("Prefabs")]
    public GameObject shopItemPrefab;
    
    [Header("UI Settings")]
    public float fadeSpeed = 5f;
    public KeyCode toggleKey = KeyCode.B;

    private MainBuilding mainBuilding;
    private bool isVisible;

    private void Start()
    {
        mainBuilding = GetComponent<MainBuilding>();
        if (mainBuilding == null)
        {
            Debug.LogError("MainBuildingUI: No MainBuilding component found!", this);
            enabled = false;
            return;
        }
        
        SetupUI();
        
        // Subscribe to events
        mainBuilding.OnLevelChanged += UpdateUI;
        mainBuilding.OnBuildingPurchased += (_) => UpdateUI(mainBuilding.currentLevel);
        
        // Hide UI initially
        SetUIVisibility(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleUI();
             UpdateUI(mainBuilding.currentLevel);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && isVisible)
        {
            SetUIVisibility(false);
        }

        if(Input.GetKeyDown(KeyCode.Tab)){
           
          
        }
    }

    private void SetupUI()
    {
        // Setup upgrade button
        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(() => mainBuilding.TryUpgrade());
        }
        
        // Setup close button
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => SetUIVisibility(false));
        }
        
        // Initial UI update
        UpdateUI(mainBuilding.currentLevel);
    }

    public void ToggleUI()
    {
        SetUIVisibility(!isVisible);
    }

    private void SetUIVisibility(bool visible)
    {
        isVisible = visible;
        mainPanel.alpha = visible ? 1f : 0f;
        mainPanel.blocksRaycasts = visible;
        mainPanel.interactable = visible;
    }

    private void UpdateUI(int level)
    {
        if (!gameObject.activeInHierarchy) return;

        // Update level text
        if (levelText != null)
        {
            levelText.text = $"Current Level: {level + 1}";
        }
        
        // Update upgrade info
        ResourceCost[] nextLevelCosts = mainBuilding.GetNextLevelCosts();
        if (nextLevelCosts != null)
        {
            string costs = "Upgrade Requirements:\n";
            foreach (var cost in nextLevelCosts)
            {
                costs += $"- {cost.amount} {cost.resourceType.resourceName}\n";
            }
            if (upgradeRequirementsText != null)
            {
                upgradeRequirementsText.text = costs;
            }
            if (upgradeButton != null)
            {
                upgradeButton.gameObject.SetActive(true);
                upgradeButton.interactable = mainBuilding.CanUpgrade();
            }
        }
        else
        {
            if (upgradeRequirementsText != null)
            {
                upgradeRequirementsText.text = "Maximum Level Reached";
            }
            if (upgradeButton != null)
            {
                upgradeButton.gameObject.SetActive(false);
            }
        }
        
        // Update shop items
        if (shopContainer != null)
        {
            foreach (Transform child in shopContainer)
            {
                Destroy(child.gameObject);
            }
            
            foreach (var building in mainBuilding.GetAvailableBuildings())
            {
                GameObject itemGO = Instantiate(shopItemPrefab, shopContainer);
                ShopItemTemplate item = itemGO.GetComponent<ShopItemTemplate>();
                
                if (item != null)
                {
                    

                    bool canAfford = mainBuilding.CanPurchaseBuilding(building);
                    item.Setup(building, canAfford);
                    
                    // Setup purchase button
                    Button purchaseButton = item.purchaseButton;
                    if (purchaseButton != null)
                    {
                        purchaseButton.onClick.AddListener(() => OnPurchaseClicked(building));
                    }
                }
            }
        }
    }

    private void OnPurchaseClicked(PurchasableBuilding building)
    {
        // Here you would implement your building placement system
        // For now, just place at a random position near the main building
        Vector3 randomPos = transform.position + Random.insideUnitSphere * 5f;
        randomPos.y = 0;
        mainBuilding.TryPurchaseBuilding(building, randomPos);
    }

    private void OnDestroy()
    {
        if (mainBuilding != null)
        {
            mainBuilding.OnLevelChanged -= UpdateUI;
            mainBuilding.OnBuildingPurchased -= (_) => UpdateUI(mainBuilding.currentLevel);
        }
    }
}