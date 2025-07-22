using UnityEngine;
using UnityEngine.UIElements;


[CreateAssetMenu(fileName = "GameGridData", menuName = "VACSummerProject/GameGridData")]
public class GameGridData : ScriptableObject
{
    [field:SerializeField] public int Width { get; private set; }
    [field:SerializeField] public int Height { get; set; }
    public GridObjectData[,] GridData { get; private set; }
    
    
}