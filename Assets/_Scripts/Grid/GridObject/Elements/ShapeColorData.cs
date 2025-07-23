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
    
    public Dictionary<ShapeColor, ShaderColors> ShapeColorColorsMap { get; private set; }
    public Dictionary<ShapeColor, Material> ShapeColorMaterialsMap { get; private set; }

    private void Awake()
    {
        ShapeColors = new List<ShapeColor>();
        Colors = new List<ShaderColors>();
        Materials = new List<Material>();
        ShapeColorColorsMap = new Dictionary<ShapeColor, ShaderColors>();
        ShapeColorMaterialsMap = new Dictionary<ShapeColor, Material>();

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
        ShapeColorColorsMap ??= new Dictionary<ShapeColor, ShaderColors>();
        ShapeColorMaterialsMap ??= new Dictionary<ShapeColor, Material>();
        
        ShapeColorColorsMap.Clear();
        ShapeColorMaterialsMap.Clear();

        FillDictionaries();
        ChangeMaterialColors();
    }

    private void FillDictionaries()
    {
        if (ShapeColors.Count != Colors.Count || ShapeColors.Count != Materials.Count) return;
        
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            ShapeColorColorsMap.Add(ShapeColors[i], Colors[i]);
            ShapeColorMaterialsMap.Add(ShapeColors[i], Materials[i]);
        }
    }

    private void ChangeMaterialColors()
    {
        if (ShapeColors.Count != Colors.Count || ShapeColors.Count != Materials.Count) return;
        
        for (int i = 0; i < Materials.Count; i++)
        {
            if (Materials[i] == null) continue;

            Materials[i].SetColor("_Color_Base", Colors[i].BaseColor);
            Materials[i].SetColor("_Color_Cell_Shading", Colors[i].CellShadingColor);
        }
    }

    public Color GetColor(ShapeColor color)
    {
        if (ShapeColorColorsMap == null)
            return Color.red;
        
        if (ShapeColorColorsMap.TryGetValue(color, out ShaderColors value)) return value.BaseColor;
        
        return Color.green;
    }
}

[Serializable]
public struct ShaderColors
{
    public Color BaseColor;
    public Color CellShadingColor;
}
