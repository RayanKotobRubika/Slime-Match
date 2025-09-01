using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeColorMap", menuName = "VACSummerProject/Shape List")]
public class ShapeList : ScriptableObject
{
    [field:SerializeField] public List<Shape> Shapes { get; private set; }
}
