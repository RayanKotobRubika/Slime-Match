using System;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(GameGridData))]
public class GameGridDataEditor : Editor
{
    private GameGridData _data;
    
    private GridObjectData[,] _gridObjectsData;

    private void OnEnable()
    {
        _data = (GameGridData)target;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        serializedObject.Update();

        GUILayout.Space(15f);
        
        // Draw your custom button
        if (GUILayout.Button("Generate Grid"))
        {
            
        }
        
        GUILayout.Space(15f);
    }

    private void LoadGridFromData()
    {
         
    }
}