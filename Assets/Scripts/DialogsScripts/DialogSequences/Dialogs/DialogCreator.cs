using UnityEngine;
using UnityEditor;

public static class DialogCreator
{
    [MenuItem("Assets/Create/Dialog (Quick)", priority = 0)]
    public static void CreatePage()
    {
        // create instance
        DialogSequence asset = ScriptableObject.CreateInstance<DialogSequence>();

        // pick default path
        string path = "Assets\\Scripts\\DialogsScripts\\DialogSequences\\Dialogs"; 
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(path,"Dialogs");
        }

        // unique asset name
        string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/NewDialog.asset");

        // save asset
        AssetDatabase.CreateAsset(asset, assetPathAndName);
        AssetDatabase.SaveAssets();

        // focus & select
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
    }
}