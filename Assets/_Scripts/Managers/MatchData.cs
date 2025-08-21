using System.Collections.Generic;
using UnityEngine;

public class MatchData
{
    public Shape Shape1;
    public Shape Shape2;
    public Vector2Int Angle1;
    public Vector2Int Angle2;
    public List<Vector2Int> Path;
    public float TravelDuration;

    public MatchData()
    {
        Shape1 = null;
        Shape2 = null;
        Angle1 = new Vector2Int(-1, -1);
        Angle2 = new Vector2Int(-1, -1);
        TravelDuration = 0f;
    }

    public MatchData(Shape shape1, Shape shape2, Vector2Int angle1, Vector2Int angle2, float travelDuration)
    {
        Shape1 = shape1;
        Shape2 = shape2;
        Angle1 = angle1;
        Angle2 = angle2;
        TravelDuration = travelDuration;
    }

    public void GetPath()
    {
        Path = new List<Vector2Int>();
        Vector2Int lastPoint = new Vector2Int(Shape1.GridX, Shape1.GridY);
        
        Path.Add(lastPoint);

        if (Angle1 != Vector2Int.one * -1)
        {
            Path.AddRange(GetLine(lastPoint ,Angle1, false, true));
            lastPoint = Angle1;
        }

        if (Angle2 != Vector2Int.one * -1)
        {
            Path.AddRange(GetLine(Angle1 ,Angle2, false, true));
            lastPoint = Angle2;
        }
        
        Path.AddRange(GetLine(lastPoint, new Vector2Int(Shape2.GridX, Shape2.GridY), false, true));
        
        Debug.Log(Path.Count);
    }
    
    private List<Vector2Int> GetLine(Vector2Int a, Vector2Int b, bool includeA, bool includeB)
    {
        List<Vector2Int> line = new List<Vector2Int>();

        if (a.x == b.x) // Vertical
        {
            int dir = b.y > a.y ? 1 : -1;
            for (int y = a.y; y != b.y + dir; y += dir)
            {
                Vector2Int point = new Vector2Int(a.x, y);
                if ((point == a && !includeA) || (point == b && !includeB))
                    continue;
                line.Add(point);
            }
        }
        else if (a.y == b.y) // Horizontal
        {
            int dir = b.x > a.x ? 1 : -1;
            for (int x = a.x; x != b.x + dir; x += dir)
            {
                Vector2Int point = new Vector2Int(x, a.y);
                if ((point == a && !includeA) || (point == b && !includeB))
                    continue;
                line.Add(point);
            }
        }

        return line;
    }
}