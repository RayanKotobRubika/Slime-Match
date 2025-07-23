using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


[CreateAssetMenu(fileName = "GameGridData", menuName = "VACSummerProject/GameGridData")]
public class GameGridData : ScriptableObject
{
    [field:SerializeField] public int Width { get; private set; }
    [field:SerializeField] public int Height { get; set; }
    [field:SerializeField] public ShapeColorData ColorMap { get; private set; }
    [field:SerializeField] public List<Shape> AllowedShapes { get; private set; }
    [field:SerializeField] public List<ShapeColor> AllowedShapeColors { get; private set; }
    
    public GridObjectData[,] GridData { get; private set; }
    
    
}