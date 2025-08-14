using UnityEngine;

public class Shape : GridObject
{
    public ShapeColor Color;

    public void ChangeAnimationSpeed(float value)
    {
        _animator.speed = value;
    }
}