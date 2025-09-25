using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class BuildingManager : MonoBehaviour
{
    public static BuildingManager Instance { get; private set; }
    public MainBuilding mainBuilding;
   // [SerializeField] private BuildingMenuUI menuUI;
    private IslandTilesScript selectedTile;
    private Camera mainCamera;

    private void Awake()
    {
        Instance = this;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        HandleTileSelection();
    }

    private void HandleTileSelection()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                IslandTilesScript tile = hit.collider.GetComponent<IslandTilesScript>();
                if (tile != null)
                {
                    SelectTile(tile);
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClearSelection();
        }
    }

    public void SelectTile(IslandTilesScript tile)
    {
        if (selectedTile != null)
            selectedTile.HighlightTile(false);

        selectedTile = tile;
        selectedTile.OnSelected();
        //menuUI.ShowMenu(mainBuilding.GetAvailableBuildings());
    }

    public void PlaceBuilding(PurchasableBuilding building)
    {
        if (selectedTile != null && mainBuilding.CanPurchaseBuilding(building))
        {
            if (selectedTile.PlaceBuilding(building.buildingPrefab))
            {
                mainBuilding.TryPurchaseBuilding(building, selectedTile.transform.position);
                ClearSelection();
            }
        }
    }

    private void ClearSelection()
    {
        if (selectedTile != null)
        {
            selectedTile.HighlightTile(false);
            selectedTile = null;
        }
        //menuUI.HideMenu();
    }
}