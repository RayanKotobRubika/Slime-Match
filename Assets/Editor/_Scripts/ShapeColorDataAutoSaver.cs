using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class ShapeColorDataAutoSaver
{
    static ShapeColorDataAutoSaver()
    {
        EditorApplication.delayCall += OnEditorReload;
    }

    private static void OnEditorReload()
    {
        string[] guids = AssetDatabase.FindAssets("t:ShapeColorData");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ShapeColorData asset = AssetDatabase.LoadAssetAtPath<ShapeColorData>(path);

            if (asset != null)
            {
                asset.SaveData();
                EditorUtility.SetDirty(asset);
            }
        }

        AssetDatabase.SaveAssets();
    }
}