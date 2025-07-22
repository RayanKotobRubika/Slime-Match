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

        // Ensure the lists are initialized
        if (_data.ShapeColors == null || _data.Colors == null || _data.Materials == null)
        {
            EditorGUILayout.HelpBox("Lists not initialized. Make sure 'Awake()' has run.", MessageType.Warning);
            return;
        }

        int count = _data.ShapeColors.Count;

        for (int i = 0; i < count; i++)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField(_data.ShapeColors[i].ToString(), EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();

            if (i < _data.Colors.Count)
                _data.Colors[i] = EditorGUILayout.ColorField(_data.Colors[i]);
            else
                _data.Colors.Add(Color.white);

            if (i < _data.Materials.Count)
                _data.Materials[i] = (Material)EditorGUILayout.ObjectField(_data.Materials[i], typeof(Material), false);
            else
                _data.Materials.Add(null);

            EditorGUILayout.EndHorizontal();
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