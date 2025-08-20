using UnityEngine;

public class Shape : GridObject
{
    public ShapeColor Color;

    public void Match(MatchData matchData)
    {
        if (matchData.Angle1 != Vector2.one * -1)
        {
            
        }
    }
    
    public void ChangeAnimationSpeed(float value)
    {
        _animator.speed = value;
    }
}