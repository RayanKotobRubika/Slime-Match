using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCollection", menuName = "VACSummerProject/Player/Collection")]
public class PlayerCollection : ScriptableObject
{
    [field: SerializeField] public List<ShapeColor> ShapeColors;
    [field: SerializeField] public List<Shape> Shapes;

    public void ChangeShape(Shape shape)
    {
        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (shape.Color != ShapeColors[i]) continue;
            
            Shapes[i] = shape;
            return;
        }
    }

    public Shape GetShape(ShapeColor shapeColor)
    {
        Shape shape = null;

        for (int i = 0; i < ShapeColors.Count; i++)
        {
            if (shapeColor != ShapeColors[i]) continue;
            
            shape = Shapes[i];
        }
        
        return shape;
    }
}
