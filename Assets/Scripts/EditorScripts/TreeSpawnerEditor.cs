
using UnityEngine;

#if UNITY_EDITOR

using UnityEditor;

#endif

[ExecuteInEditMode]
public class TreeSpawnerEditor : MonoBehaviour
{
#if UNITY_EDITOR

    [Header("Tree Settings")]
    public GameObject treePrefab;
    public int treeCount = 100;
    public float areaSize = 100f;

    [Header("Terrain Settings")]
    public Terrain terrain;

    [ContextMenu("Spawn Trees")]
    public void SpawnTrees()
    {
        if (treePrefab == null || terrain == null)
        {
            Debug.LogWarning("Assign a Tree Prefab and a Terrain!");
            return;
        }

        for (int i = 0; i < treeCount; i++)
        {
            float x = Random.Range(0f, areaSize);
            float z = Random.Range(0f, areaSize);

            float y = terrain.SampleHeight(new Vector3(x, 0, z)) + terrain.transform.position.y;
            Vector3 position = new Vector3(x, y, z);

            GameObject tree = (GameObject)PrefabUtility.InstantiatePrefab(treePrefab, this.transform);
            tree.transform.position = position;
        }
    }
#endif
}

