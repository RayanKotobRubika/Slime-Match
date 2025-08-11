using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ShapeColorData))]
public class ShapeColorDataEditor : Editor
{
    private SerializedProperty shapeColorsProp;
    private SerializedProperty colorsProp;
    private SerializedProperty materialsProp;

    private void OnEnable()
    {
        shapeColorsProp = serializedObject.FindProperty("<ShapeColors>k__BackingField");
        colorsProp = serializedObject.FindProperty("<Colors>k__BackingField");
        materialsProp = serializedObject.FindProperty("<Materials>k__BackingField");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        if (shapeColorsProp == null || colorsProp == null || materialsProp == null)
        {
            EditorGUILayout.HelpBox("Lists not initialized", MessageType.Warning);
            return;
        }

        int count = shapeColorsProp.arraySize;

        for (int i = 0; i < count; i++)
        {
            EditorGUILayout.BeginVertical("box");

            SerializedProperty shapeColor = shapeColorsProp.GetArrayElementAtIndex(i);
            SerializedProperty shaderColor = colorsProp.GetArrayElementAtIndex(i);
            SerializedProperty material = materialsProp.GetArrayElementAtIndex(i);

            EditorGUILayout.LabelField(shapeColor.enumDisplayNames[shapeColor.enumValueIndex], EditorStyles.boldLabel);

            if (i < colorsProp.arraySize)
            {
                EditorGUILayout.PropertyField(shaderColor.FindPropertyRelative("BaseColor"));
            }
            else
            {
                colorsProp.InsertArrayElementAtIndex(i);
                SerializedProperty newShaderColor = colorsProp.GetArrayElementAtIndex(i);
                newShaderColor.FindPropertyRelative("BaseColor").colorValue = Color.white;
            }

            if (i < materialsProp.arraySize)
            {
                EditorGUILayout.PropertyField(material, GUIContent.none);
            }
            else
            {
                materialsProp.InsertArrayElementAtIndex(i);
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space(10);

        if (GUILayout.Button("Save"))
        {
            serializedObject.ApplyModifiedProperties();
            ((ShapeColorData)target).SaveData();
            EditorUtility.SetDirty(target);
            AssetDatabase.SaveAssets();
        }

        serializedObject.ApplyModifiedProperties();
    }
}
