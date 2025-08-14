using System;
using UnityEngine;

public class Glass : GridObject
{
    public int Solidity = 1;
    public Shape InnerShape;

    [SerializeField] private float _shapeAnimationSlowFactor;

    public void BreakGlass()
    {
        Solidity--;
        
        InnerShape.ChangeAnimationSpeed(1f);
    }

    private void Start()
    {
        InnerShape.ChangeAnimationSpeed(_shapeAnimationSlowFactor);
    }
}