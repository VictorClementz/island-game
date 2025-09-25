using UnityEngine;

[CreateAssetMenu(fileName = "Resource", menuName = "Game/Resource")]
public class ResourceType : ScriptableObject 
{
    public string resourceName;
    public Sprite icon;
    public float baseValue;
    public bool isStackable = true;
    public int maxStackSize = 99;
    [TextArea(3,5)]
    public string description;
}
