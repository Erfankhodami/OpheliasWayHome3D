using UnityEngine;
using UnityEditor;

public static class ItemCreator
{
    [MenuItem("Assets/Create/Item (Quick)", priority = 0)]
    public static void CreatePage()
    {
        // create instance
        var asset = ScriptableObject.CreateInstance<InventoryItem>();

        // pick default path
        string path = "Assets\\Scripts\\InventoryScripts\\Items"; 
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(path,"Items");
        }

        // unique asset name
        string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/NewItem.asset");

        // save asset
        AssetDatabase.CreateAsset(asset, assetPathAndName);
        AssetDatabase.SaveAssets();

        // focus & select
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }
}