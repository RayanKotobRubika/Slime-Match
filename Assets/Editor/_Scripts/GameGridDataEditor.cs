using UnityEditor;
using UnityEngine;


[CustomEditor(typeof(GameGridData))]
public class GameGridDataEditor : Editor
{
    private int _tempWidth;
    private int _tempHeight;
    
    private Color[] _colors = new Color[] { Color.red, Color.green, Color.blue, Color.yellow };
    
    public override void OnInspectorGUI()
    {
        GameGridData cycler = (GameGridData)target;

        GUILayout.Space(10);
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.normal.background = TextureFromColor(_colors[cycler.Height % _colors.Length]);

        if (GUILayout.Button(GUIContent.none, style, GUILayout.Height(50)))
        {
            cycler.Height = (cycler.Height + 1) % _colors.Length;
            EditorUtility.SetDirty(cycler);
        }

        GUILayout.Space(10);
        base.OnInspectorGUI();
    } 
        
    private Texture2D TextureFromColor(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }
}