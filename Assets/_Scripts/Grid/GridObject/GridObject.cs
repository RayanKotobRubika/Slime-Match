using UnityEngine;

public class GridObject : MonoBehaviour
{
    public int gridX;
    public int gridY;
    
    public Vector2Int Coords => new Vector2Int(gridX, gridY);
}