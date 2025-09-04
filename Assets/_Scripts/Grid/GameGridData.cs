using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


[CreateAssetMenu(fileName = "GameGridData", menuName = "VACSummerProject/GameGridData")]
public class GameGridData : ScriptableObject
{
    [Header("Size")]
    [field:SerializeField] public int Width { get; private set; }
    [field:SerializeField] public int Height { get; set; }
    
    [Header("Coloring")]
    [field:SerializeField] public ShapeColorData ColorMap { get; private set; }
    
    [Header("Level Elements")]
    [field:SerializeField] public List<ShapeColor> AllowedShapeColors { get; private set; }
    [field:SerializeField] public Wall WallPrefab { get; private set; }
    [field:SerializeField] public Glass GlassPrefab { get; private set; }
    [field:SerializeField] public GameObject TilePrefab { get; private set; }

    public List<GridObjectData> GridData;
    
    [Header("Timer")]
    [field:SerializeField] public float Timer { get; private set; }
    
}