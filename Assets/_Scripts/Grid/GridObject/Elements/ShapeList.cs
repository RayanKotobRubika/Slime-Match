using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeColorMap", menuName = "VACSummerProject/Shape List")]
public class ShapeList : ScriptableObject
{
    [field:SerializeField] public List<Shape> Shapes { get; private set; }

    public List<Shape> GetShapesOfColor(ShapeColor color)
    {
        return Shapes.Where(shape => shape.Color == color).ToList();
    }
    
    public List<Shape> GetShapesOfType(ShapeType type)
    {
        return Shapes.Where(shape => shape.ShapeType == type).ToList();
    }
}
