using UnityEngine;

[CreateAssetMenu(fileName = "InventoryItem", menuName = "ScriptableObjects/InventoryItem")]
[System.Serializable]
public class InventoryItem : ScriptableObject
{
    public string name;
    public GameObject iconPrefab;
}
