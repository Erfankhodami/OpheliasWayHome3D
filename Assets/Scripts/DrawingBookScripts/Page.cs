using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Page", menuName = "ScriptableObjects/Page")]
[System.Serializable]
public class Page : ScriptableObject
{ 
    public int pageNumber;
    public Sprite image;
}
