using UnityEngine;

public class IslandTilesScript : MonoBehaviour
{
    public bool isOccupied { get; private set; }
    public GameObject currentBuilding { get; private set; }
    private Material originalMaterial;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        originalMaterial = meshRenderer.material;
    }

    public void OnSelected()
    {
        if (!isOccupied)
        {
           // BuildingManager.Instance.ShowBuildingMenu(this);
            HighlightTile(true);
        }
    }

    public bool PlaceBuilding(GameObject buildingPrefab)
    {
        if (isOccupied) return false;

        Vector3 position = transform.position;
        currentBuilding = Instantiate(buildingPrefab, position, Quaternion.identity);
        isOccupied = true;
        return true;
    }

    public void HighlightTile(bool highlight)
    {
        if (highlight)
        {
            meshRenderer.material.EnableKeyword("_EMISSION");
            meshRenderer.material.SetColor("_EmissionColor", Color.yellow);
        }
        else
        {
            meshRenderer.material = originalMaterial;
        }
    }
}


