using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ShapeColorData))]
public class ShapeColorDataEditor : Editor
{
    private ShapeColorData _data;

    private void OnEnable()
    {
        _data = (ShapeColorData)target;

        int enumCount = System.Enum.GetValues(typeof(ShapeColor)).Length;

        _data.ShapeColors ??= new List<ShapeColor>();
        _data.Colors ??= new List<Color>();
        _data.BackgroundColors ??= new List<Color>();
        _data.Materials ??= new List<Material>();

        if (_data.ShapeColors.Count == enumCount && _data.Colors.Count == enumCount && _data.BackgroundColors.Count == enumCount && _data.Materials.Count == enumCount) return;
        
        _data.ShapeColors.Clear();
        _data.Colors.Clear();
        _data.BackgroundColors.Clear();
        _data.Materials.Clear();

        foreach (ShapeColor shapeColor in System.Enum.GetValues(typeof(ShapeColor)))
        {
            _data.ShapeColors.Add(shapeColor);
            _data.Colors.Add(Color.white);
            _data.BackgroundColors.Add(Color.white);
            _data.Materials.Add(null);
        }

        EditorUtility.SetDirty(_data);
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.LabelField("Shape Color Settings", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        for (int i = 0; i < _data.ShapeColors.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(_data.ShapeColors[i].ToString(), EditorStyles.boldLabel);

            _data.Colors[i] = EditorGUILayout.ColorField("Color", _data.Colors[i]);
            _data.BackgroundColors[i] = EditorGUILayout.ColorField("Background Color", _data.BackgroundColors[i]);
            _data.Materials[i] = (Material)EditorGUILayout.ObjectField("Material", _data.Materials[i], typeof(Material), false);

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("Save"))
        {
            ApplyColorsToMaterials();
            EditorUtility.SetDirty(_data);
            AssetDatabase.SaveAssets();
        }

        serializedObject.ApplyModifiedProperties();
    }

    private void ApplyColorsToMaterials()
    {
        for (int i = 0; i < _data.Materials.Count; i++)
        {
            if (_data.Materials[i] == null) continue;
            
            Undo.RecordObject(_data.Materials[i], "Change Material Color");
            _data.Materials[i].SetColor("_Color_Base", _data.Colors[i]);
            EditorUtility.SetDirty(_data.Materials[i]);
        }
    }
}
