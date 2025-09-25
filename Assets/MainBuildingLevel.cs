using UnityEngine;

[CreateAssetMenu(fileName = "New Level", menuName = "Island Architect/Main Building Level")]
public class MainBuildingLevel : ScriptableObject
{
    public int level;
    public GameObject buildingVisuals;
    public ResourceCost[] upgradeCost;
    public PurchasableBuilding[] availableBuildings;
    [TextArea(3,5)]
    public string description;
}

