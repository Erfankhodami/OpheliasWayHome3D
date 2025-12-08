using UnityEngine;
using UnityEditor;

public static class PageCreator
{
    [MenuItem("Assets/Create/Page (Quick)", priority = 0)]
    public static void CreatePage()
    {
        // create instance
        Page asset = ScriptableObject.CreateInstance<Page>();

        // pick default path
        string path = "Assets/Scripts/DrawingBookScripts/Pages"; 
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(path,"Pages");
        }

        // unique asset name
        string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/NewPage.asset");

        // save asset
        AssetDatabase.CreateAsset(asset, assetPathAndName);
        AssetDatabase.SaveAssets();

        // focus & select
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }
}