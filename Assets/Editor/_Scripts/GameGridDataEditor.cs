using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(GameGridData))]
public class GameGridDataEditor : Editor
{
    private int _tempWidth;
    private int _tempHeight;
    
    public override void OnInspectorGUI()
    {
        //base.OnInspectorGUI();
        
        serializedObject.Update();

        GUILayout.Space(15f);
        
        
        GUILayout.Space(15f);
    }
}