using UnityEngine;



[System.Serializable]
public class ResourceCost
{
    public ResourceType resourceType;
    public int amount;
}

[CreateAssetMenu(fileName = "PurchasableBuilding", menuName = "Buildings/PurchasableBuilding")]



public class PurchasableBuilding : ScriptableObject
{
   public string buildingName;
    public GameObject buildingPrefab;
    public Sprite icon;
    public ResourceCost[] cost;
    public int requiredMainBuildingLevel = 1;
    [TextArea(3,5)]
    public string description;
}



