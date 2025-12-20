using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "InventoryItem", menuName = "ScriptableObjects/InventoryItem")]
[System.Serializable]
public class InventoryItem : ScriptableObject
{
    public new string name;
    public GameObject iconPrefab;
    public GameObject modelPrefab;
    public GameObject inHandPrefab;
    public bool consumable;

    public bool Equals(InventoryItem other)
    {
        return other != null && name == other.name;
    }
}
