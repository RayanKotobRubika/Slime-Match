using UnityEngine;

public class MatchData
{
    public Shape Shape1;
    public Shape Shape2;
    public Vector2 Angle1;
    public Vector2 Angle2;

    public MatchData()
    {
        Shape1 = null;
        Shape2 = null;
        Angle1 = new Vector2(-1, -1);
        Angle2 = new Vector2(-1, -1);
    }

    public MatchData(Shape shape1, Shape shape2, Vector2 angle1, Vector2 angle2)
    {
        Shape1 = shape1;
        Shape2 = shape2;
        Angle1 = angle1;
        Angle2 = angle2;
    }
}