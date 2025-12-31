using UnityEngine;
using UnityEditor; // Required for handling undos and editor logic

public class PoleGeneratorEditor : MonoBehaviour
{
    
    public GameObject polePrefab;
    public int numberOfPoles = 10;

    [ContextMenu("Generate Poles (Edit Mode)")]
    public void GeneratePoles()
    {
        if (polePrefab == null)
        {
            Debug.LogError("Please assign a Pole Prefab first!");
            return;
        }

        // 1. Get the length of the mesh (including wires)
        MeshRenderer renderer = polePrefab.GetComponentInChildren<MeshRenderer>();
        if (renderer == null) return;

        // We use 'extents' or 'size' to find how long the object is on the Z axis
        float poleLength = renderer.bounds.size.z;

        // 2. Loop and Create
        for (int i = 0; i < numberOfPoles; i++)
        {
            Vector3 spawnPos = transform.position + (transform.forward * i * poleLength);
            
            // Use PrefabUtility so they stay linked to your original prefab
            GameObject newPole = (GameObject)PrefabUtility.InstantiatePrefab(polePrefab);
            
            newPole.transform.position = spawnPos;
            newPole.transform.rotation = transform.rotation;
            newPole.transform.parent = this.transform;

            // This tells Unity that the scene has changed so you can save it
            Undo.RegisterCreatedObjectUndo(newPole, "Generate Poles");
        }
        
        Debug.Log($"Generated {numberOfPoles} poles at {poleLength} units apart.");
    }

    [ContextMenu("Clear Poles")]
    public void ClearPoles()
    {
        // Clean up the poles if you want to regenerate them
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }
}