using System;
using UnityEngine;

[Serializable]
public class GridObjectData
{
    // General
    public GridObjectType Type;
    
    // Shape
    public int AllowedShapesIndex;
    public int AllowedShapeColorsIndex;
    
    // Glass
    public int Solidity;
    
    public GridObjectData()
    {
        Type = GridObjectType.Null;
        AllowedShapesIndex = 0;
        AllowedShapeColorsIndex = 0;
        Solidity = 1;
    }

    public GridObjectData(GridObjectType type, int allowedShapesIndex, int allowedShapeColorsIndex, int solidity)
    {
        Type = type;
        AllowedShapesIndex = allowedShapesIndex;
        AllowedShapeColorsIndex = allowedShapeColorsIndex;
        Solidity = solidity;
    }

    public GridObjectData(GridObjectData data)
    {
        Type = data.Type;
        AllowedShapesIndex = data.AllowedShapesIndex;
        AllowedShapeColorsIndex = data.AllowedShapeColorsIndex;
        Solidity = data.Solidity;
    }
}