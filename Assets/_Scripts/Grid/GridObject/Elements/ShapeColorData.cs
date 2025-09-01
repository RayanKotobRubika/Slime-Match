using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeColorMap", menuName = "VACSummerProject/Shape Color")]
public class ShapeColorData : ScriptableObject
{
    [field: SerializeField] public List<ShapeColor> ShapeColors;
    [field: SerializeField] public List<Color> Colors;
    [field: SerializeField] public List<Color> BackgroundColors;
    [field: SerializeField] public List<Material> Materials;

    public Color GetColor(ShapeColor color)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (ShapeColors[i] == color) 
                return Colors[i];
        }
        return Color.red;
    }
    
    public Color GetBackgroundColor(ShapeColor color)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (ShapeColors[i] == color) 
                return BackgroundColors[i];
        }
        return Color.red;
    }

    public Material GetMaterial(ShapeColor color)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (ShapeColors[i] == color) 
                return Materials[i];
        }
        return null;
    }
}
