using UnityEngine;

public struct GridObjectData
{
    // General
    public GridObjectType Type;
    
    // Shape
    public int AllowedShapesIndex;
    public ShapeColor AllowedShapeColorsIndex;
    
    // Glass
    public int Solidity;
}