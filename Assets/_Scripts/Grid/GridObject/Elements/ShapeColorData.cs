using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeColorMap", menuName = "VACSummerProject/Shape Color")]
public class ShapeColorData : ScriptableObject
{
    public List<ShapeColor> ShapeColors { get; private set; }
    public List<ShaderColors> Colors { get; private set; }
    public List<Material> Materials { get; private set; }

    private void Awake()
    {
        ShapeColors = new List<ShapeColor>();
        Colors = new List<ShaderColors>();
        Materials = new List<Material>();

        foreach (ShapeColor shapeColor in Enum.GetValues(typeof(ShapeColor)))
        {
            ShapeColors.Add(shapeColor);
        }
    }

    public void SaveData()
    {
        ShapeColors ??= new List<ShapeColor>();
        Colors ??= new List<ShaderColors>();
        Materials ??= new List<Material>();

        ChangeMaterialColors();
    }

    private void ChangeMaterialColors()
    {
        if (ShapeColors.Count != Colors.Count || ShapeColors.Count != Materials.Count) return;
        
        for (int i = 0; i < Materials.Count; i++)
        {
            if (Materials[i] == null) continue;

            Materials[i].SetColor("_Color_Base", Colors[i].BaseColor);
            Materials[i].SetColor("_Color_Cell_Shading", Colors[i].CellShadingColor);
            Materials[i].SetFloat("_shade", Colors[i].Shade);
        }
    }

    public Color GetColor(ShapeColor color)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (ShapeColors[i] == color) 
                return Colors[i].BaseColor;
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

[Serializable]
public struct ShaderColors
{
    public Color BaseColor;
    public Color CellShadingColor;
    public float Shade;
}
