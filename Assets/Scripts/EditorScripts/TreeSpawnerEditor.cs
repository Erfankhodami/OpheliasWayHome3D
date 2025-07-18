/*using UnityEditor;
using UnityEngine;

public class TreeSpawnerEditor : EditorWindow
{
    GameObject treePrefab;
    int treeCount = 100;
    Vector2 areaSize = new Vector2(100, 100);

    [MenuItem("Tools/Tree Spawner")]
    public static void ShowWindow()
    {
        GetWindow<TreeSpawnerEditor>("Tree Spawner");
    }

    void OnGUI()
    {
        GUILayout.Label("Random Tree Spawner", EditorStyles.boldLabel);
        treePrefab = (GameObject)EditorGUILayout.ObjectField("Tree Prefab", treePrefab, typeof(GameObject), false);
        treeCount = EditorGUILayout.IntField("Tree Count", treeCount);
        areaSize = EditorGUILayout.Vector2Field("Area Size (X, Z)", areaSize);

        if (GUILayout.Button("Spawn Trees"))
        {
            SpawnTrees();
        }
    }

    void SpawnTrees()
    {
        if (treePrefab == null)
        {
            Debug.LogError("Assign a tree prefab first!");
            return;
        }

        GameObject parent = new GameObject("SpawnedTrees");

        for (int i = 0; i < treeCount; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2),
                0f,
                Random.Range(-areaSize.y / 2, areaSize.y / 2)
            );

            GameObject tree = (GameObject)PrefabUtility.InstantiatePrefab(treePrefab);
            tree.transform.position = pos;
            tree.transform.SetParent(parent.transform);
        }
    }
}*/