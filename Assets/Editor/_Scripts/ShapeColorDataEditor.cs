using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShapeColorData))]
public class ShapeColorDataEditor : Editor
{
    private ShapeColorData _data;

    private void OnEnable()
    {
        _data = (ShapeColorData)target;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (_data.ShapeColors == null || _data.Colors == null || _data.Materials == null)
        {
            EditorGUILayout.HelpBox("Lists not initialized", MessageType.Warning);
            return;
        }

        int count = _data.ShapeColors.Count;

        for (int i = 0; i < count; i++)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField(_data.ShapeColors[i].ToString(), EditorStyles.boldLabel);

            if (i < _data.Colors.Count)
            {
                ShaderColors shaderColor = _data.Colors[i];

                shaderColor.BaseColor = EditorGUILayout.ColorField("Base Color", shaderColor.BaseColor);
                shaderColor.CellShadingColor = EditorGUILayout.ColorField("Cell Shading", shaderColor.CellShadingColor);
                shaderColor.Shade = EditorGUILayout.FloatField("Shade", shaderColor.Shade);

                _data.Colors[i] = shaderColor;
            }
            else
            {
                _data.Colors.Add(new ShaderColors
                {
                    BaseColor = Color.white,
                    CellShadingColor = Color.gray,
                    Shade = 0
                });
            }

            if (i < _data.Materials.Count)
                _data.Materials[i] = (Material)EditorGUILayout.ObjectField(_data.Materials[i], typeof(Material), false);
            else
                _data.Materials.Add(null);

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Save"))
        {
            _data.SaveData();
            
            EditorUtility.SetDirty(_data);
            AssetDatabase.SaveAssets();
        }

        serializedObject.ApplyModifiedProperties();
    }
}