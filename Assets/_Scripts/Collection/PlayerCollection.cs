using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCollection", menuName = "VACSummerProject/Player/Collection")]
public class PlayerCollection : ScriptableObject
{
    [field: SerializeField] public List<ShapeColor> ShapeColors;
    [field: SerializeField] public List<Shape> EquippedShapes;
    [field: SerializeField] public List<Shape> UnlockedShapes;

    public void UnlockShape(Shape shape)
    {
        if (UnlockedShapes.Contains(shape)) return;
        
        UnlockedShapes.Add(shape);
    }

    public void EquipShape(Shape shape)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (shape.Color != ShapeColors[i]) continue;
            
            EquippedShapes[i] = shape;
            return;
        }
    }

    public Shape GetShapeByColor(ShapeColor color)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (color != ShapeColors[i]) continue;
            
            return EquippedShapes[i];
        }

        return null;
    }

    public bool IsShapeEquipped(Shape shape)
    {
        return EquippedShapes.Contains(shape);
    }

    public bool IsShapeUnlocked(Shape shape)
    {
        return UnlockedShapes.Contains(shape);
    }

    public Shape GetShape(ShapeColor shapeColor)
    {
        Shape shape = null;

        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (shapeColor != ShapeColors[i]) continue;
            
            shape = EquippedShapes[i];
        }
        
        return shape;
    }
}
