using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
// ReSharper disable All


[CustomEditor(typeof(GameGridData))]
public class GameGridDataEditor : Editor
{
    private GameGridData _data;
    
    private List<GridObjectData> _gridObjectsData;

    private void OnEnable()
    {
        _data = (GameGridData)target;

        if (_data.GridData == null || _data.GridData.Count == 0) HandleWidthHeightChange();
        else
        {
            _gridObjectsData = new List<GridObjectData>();
            foreach (GridObjectData gridObjectData in _data.GridData)
            {
                _gridObjectsData.Add(new GridObjectData(gridObjectData));
            }
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector(); 
        if (EditorGUI.EndChangeCheck())
        {
            serializedObject.ApplyModifiedProperties();
            HandleWidthHeightChange();
        }
        else
        {
            serializedObject.ApplyModifiedProperties();
        }

        GUILayout.Space(15f);

        GUILayout.Label("Grid", EditorStyles.boldLabel);
        GenerateButtonsFromGridData();

        GUILayout.Space(15f);

        if (GUILayout.Button("Save"))
        {
            _data.GridData.Clear();

            foreach (GridObjectData gridObject in _gridObjectsData)
            {
                _data.GridData.Add(new GridObjectData(gridObject));
            }

            EditorUtility.SetDirty(_data); 
            AssetDatabase.SaveAssets(); 
            AssetDatabase.Refresh(); 
        }
    }

    private void HandleWidthHeightChange()
    {
        _gridObjectsData = new List<GridObjectData>();
        
        for (int i = 0; i < _data.Width * _data.Height; i++)
        {
            _gridObjectsData.Add(new GridObjectData());
        }
    }

    private void GenerateButtonsFromGridData()
    {
        float totalWidth = EditorGUIUtility.currentViewWidth;
        
        float margin = 25f;
        float spacing = 2f;
        int columns = _data.Width;
        int rows = _data.Height;

        float totalSpaces = spacing * Mathf.Max(columns, rows);
        float buttonSize = (totalWidth - totalSpaces - margin) / Mathf.Max(columns, rows);
        
        for (int i = 0; i < _data.Height; i++)
        {
            EditorGUILayout.BeginHorizontal();
            
            for (int j = 0; j < _data.Width; j++)
            {
                GenerateButton(_gridObjectsData[i * _data.Width + j], buttonSize, i, j);
                EditorGUILayout.Space(spacing);
            }
            
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(spacing);
        }

        GUI.backgroundColor = Color.white;
    }

    private void GenerateButton(GridObjectData gridObjectData, float buttonSize, int i, int j)
    {
        switch (gridObjectData.Type)
        {
            case GridObjectType.Null:
                DrawButton(gridObjectData, Color.grey, "", buttonSize, i, j);
                break;
            case GridObjectType.Shape:
                DrawButton(gridObjectData, GetButtonColor(gridObjectData), GetButtonTextIndex(gridObjectData), buttonSize, i, j);
                break;
            case GridObjectType.Wall:
                DrawButton(gridObjectData, Color.black, "W", buttonSize, i, j);
                break;
            case GridObjectType.Glass:
                DrawButton(gridObjectData, GetButtonColor(gridObjectData), 
                    $"{GetButtonTextIndex(gridObjectData)}G{GetButtonSolidity(gridObjectData)}", buttonSize, i, j);
                break;
        }
    }

    private void DrawButton(GridObjectData buttonData, Color buttonColor, string buttonText, float buttonSize, int i, int j)
    {
        Color color = buttonColor;
        color.a = 1f;
        
        GUI.backgroundColor = color;
            
        Rect rect = GUILayoutUtility.GetRect(buttonSize, buttonSize, GUILayout.Width(buttonSize), GUILayout.Height(buttonSize));
        
        EditorGUI.DrawRect(rect, color);

        GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            normal =
            {
                textColor = Color.white,
                background = null
            },
            fontStyle = FontStyle.Bold
        };

        GUI.Label(rect, buttonText, labelStyle);

        Event e = Event.current;

        if (e.type == EventType.MouseUp && rect.Contains(e.mousePosition))
        {
            // Change Color (If Possible)
            if (e.button == 0 && e.shift)
            {
                if ((buttonData.Type == GridObjectType.Shape || buttonData.Type == GridObjectType.Glass))
                    buttonData.AllowedShapeColorsIndex = (buttonData.AllowedShapeColorsIndex + 1) % _data.AllowedShapeColors.Count;
            }
            // Change Shape (If Possible)
            else if (e.button == 0 && e.alt)
            {
                if ((buttonData.Type == GridObjectType.Shape || buttonData.Type == GridObjectType.Glass))
                    buttonData.AllowedShapesIndex = (buttonData.AllowedShapesIndex + 1) % _data.AllowedShapes.Count;
            }
            // Change Solidity (If Possible)
            else if (e.button == 0 && e.control)
            {
                if ((buttonData.Type == GridObjectType.Shape || buttonData.Type == GridObjectType.Glass))
                    buttonData.Solidity = (buttonData.Solidity % 4) + 1;
            }
            // Change Type
            else if (e.button == 0)
            {
                buttonData.Type = (GridObjectType)(((int)buttonData.Type + 1) % Enum.GetValues(typeof(GridObjectType)).Length);
            }
            
            _gridObjectsData[i * _data.Width + j] = new GridObjectData(buttonData);
            
            e.Use();
        }
    }

    private Color GetButtonColor(GridObjectData buttonData)
    {
        return _data.ColorMap == null ? Color.white : _data.ColorMap.GetColor(_data.AllowedShapeColors[buttonData.AllowedShapeColorsIndex]);
    }
    

    private string GetButtonTextIndex(GridObjectData buttonData) => buttonData.AllowedShapesIndex.ToString();
    private string GetButtonSolidity(GridObjectData buttonData) => buttonData.Solidity.ToString();
}