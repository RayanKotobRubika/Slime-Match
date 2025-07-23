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

        LoadGridFromData();
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        
        serializedObject.Update();

        GUILayout.Space(15f);
        
        GUILayout.Label("Grid Buttons", EditorStyles.boldLabel);

        GenerateButtonsFromGridData();
        
        GUILayout.Space(15f);
    }

    private void LoadGridFromData()
    {
        if (_gridObjectsData == null)
        {
            _gridObjectsData = new GridObjectData[_data.Width, _data.Height];
            return;
        }

        GenerateButtonsFromGridData();
    }

    private void GenerateButtonsFromGridData()
    {
        float totalWidth = EditorGUIUtility.currentViewWidth;

        float margin = 10f;
        float spacing = 5f;
        int columns = _data.Width;

        float totalSpacing = (columns - 1) * spacing;
        float totalMargins = 2 * margin;
        float buttonSize = (totalWidth - totalSpacing - totalMargins) / columns;

        EditorGUILayout.BeginHorizontal();
        GUILayout.Space(margin);
        
        for (int i = 0; i < _data.Width; i++)
        {
            for (int j = 0; j < _data.Height; j++)
            {
                GenerateButton(_gridObjectsData[i,j], buttonSize);
                if (j < _data.Width - 1)
                    GUILayout.Space(spacing);
            }
        }
        
        GUILayout.Space(margin);
        EditorGUILayout.EndHorizontal();

        GUI.backgroundColor = Color.white;
    }

    private void GenerateButton(GridObjectData gridObjectData, float buttonSize)
    {
        switch (gridObjectData.Type)
        {
            case GridObjectType.Null:
                GenerateButton(gridObjectData, Color.grey, "", buttonSize);
                break;
            case GridObjectType.Shape:
                GenerateButton(gridObjectData, GetButtonColor(gridObjectData), GetButtonTextIndex(gridObjectData), buttonSize);
                break;
            case GridObjectType.Wall:
                GenerateButton(gridObjectData, Color.black, "W", buttonSize);
                break;
            case GridObjectType.Glass:
                GenerateButton(gridObjectData, GetButtonColor(gridObjectData), $"{GetButtonTextIndex(gridObjectData)}G", buttonSize);
                break;
        }
    }

    private void GenerateButton(GridObjectData buttonData, Color buttonColor, string buttonText, float buttonSize)
    {
        GUI.backgroundColor = _data.ColorMap.GetColor(_data.AllowedShapeColors[buttonData.AllowedShapesIndex]);
            
        Rect rect = GUILayoutUtility.GetRect(buttonSize, buttonSize, GUILayout.Width(buttonSize), GUILayout.Height(buttonSize));
        
        if (GUI.Button(rect, buttonText))
        {
            // TODO : Perform on Click Logic here
        }
    }
    
    private Color GetButtonColor(GridObjectData buttonData) => _data.ColorMap.GetColor(_data.AllowedShapeColors[buttonData.AllowedShapeColorsIndex]);
    private string GetButtonTextIndex(GridObjectData buttonData) => buttonData.AllowedShapesIndex.ToString();
}