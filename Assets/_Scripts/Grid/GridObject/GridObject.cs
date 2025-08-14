using System;
using UnityEngine;

public class GridObject : MonoBehaviour
{
    public int gridX;
    public int gridY;
    
    public Vector2Int Coords => new Vector2Int(gridX, gridY);
    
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