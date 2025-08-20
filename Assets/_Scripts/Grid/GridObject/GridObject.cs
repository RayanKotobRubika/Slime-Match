using System;
using UnityEngine;

public class GridObject : MonoBehaviour
{
    public int GridX;
    public int GridY;
    
    public GameGrid CurrentGrid;
    
    public Vector2Int Coords => new Vector2Int(GridX, GridY);
    
    public GridObjectType Type = GridObjectType.Null;

    protected Animator _animator;

    private void Awake()
    {
        if (TryGetComponent(out Animator animator))
        {
            _animator = animator;
        }
    }
}