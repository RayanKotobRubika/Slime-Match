using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    [SerializeField] private Camera _gridCamera;
    [SerializeField] private GameGrid _gameGrid;
    
    [SerializeField] private InputReader _input;

    private Shape _selectedShape = null;

    private void Start()
    {
        _input.Touch += touched =>
        {
            if (!touched) return;

            TrySelectShape();
        };
        _input.EnablePlayerActions();
    }

    private void TrySelectShape()
    {
        Ray ray = _gridCamera.ScreenPointToRay(_input.CurrentFingerPosition);
        
        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red, 1f);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        
        if (!hit.collider.TryGetComponent<Shape>(out Shape shape)) return;

        if (_selectedShape == null || _selectedShape.Color != shape.Color || _selectedShape == shape)
        {
            _selectedShape = shape;
        }
        else
        {
            TryMatchShapes(shape);
        }
    }

    private void TryMatchShapes(Shape shape)
    {
        Shape shape1 = _selectedShape;
        Shape shape2 = shape;
        
        Debug.Log(shape1.ToString() + ", " + shape2.ToString());

        if (shape1.Color != shape2.Color) return;
        
        if (AlignmentCheckX(shape1, shape2)) MatchShapes(shape1, shape2);
        if (AlignmentCheckY(shape1, shape2)) MatchShapes(shape1, shape2);

        List<Vector2> shape1Col = GetFreeCellsInColumn(shape1);
        List<Vector2> shape1Row = GetFreeCellsInRow(shape1);
        List<Vector2> shape2Col = GetFreeCellsInColumn(shape2);
        List<Vector2> shape2Row = GetFreeCellsInRow(shape2);
        
        if (CheckRowColIntersection(shape1Col, shape2Row)) MatchShapes(shape1, shape2);
        if (CheckRowColIntersection(shape2Col, shape1Row)) MatchShapes(shape1, shape2);
        
        _selectedShape = null;
    }

    private List<Vector2> GetFreeCellsInColumn(Shape shape)
    {
        List<Vector2> freeCells = new List<Vector2> { new Vector2(shape.gridX, shape.gridY) };

        for (int x = shape.gridX - 1; x > 0; x--)
        {
            if (_gameGrid.GridObjects[x, shape.gridY] != null) break;
                
            freeCells.Insert(0, new Vector2(x, shape.gridY));
        }
        
        for (int x = shape.gridX + 1; x < _gameGrid.GridObjects.GetLength(0); x++)
        {
            if (_gameGrid.GridObjects[x, shape.gridY] != null) break;
                
            freeCells.Add(new Vector2(x, shape.gridY));
        }

        return freeCells;
    }
    
    private List<Vector2> GetFreeCellsInRow(Shape shape)
    {
        List<Vector2> freeCells = new List<Vector2> { new Vector2(shape.gridX, shape.gridY) };
        
        for (int y = shape.gridY - 1; y > 0; y--)
        {
            if (_gameGrid.GridObjects[shape.gridX, y] != null) break;
                
            freeCells.Insert(0, new Vector2(shape.gridX, y));
        }
        
        for (int y = shape.gridY + 1; y < _gameGrid.GridObjects.GetLength(0); y++)
        {
            if (_gameGrid.GridObjects[shape.gridX, y] != null) break;
                
            freeCells.Insert(0, new Vector2(shape.gridX, y));
        }

        return freeCells;
    }

    private bool AlignmentCheckX(Shape shape1, Shape shape2)
    {
        if (shape1.gridX != shape2.gridX) return false;

        int minY = Math.Min(shape1.gridY, shape2.gridY);
        int maxY = Math.Max(shape1.gridY, shape2.gridY);

        for (int y = minY + 1; y < maxY; y++)
        {
            if (_gameGrid.GridObjects[shape1.gridX, y] != null) return false;
        }

        return true;
    }
    
    private bool AlignmentCheckY(Shape shape1, Shape shape2)
    {
        if (shape1.gridY != shape2.gridY) return false;

        int minX = Math.Min(shape1.gridX, shape2.gridX);
        int maxX = Math.Max(shape1.gridX, shape2.gridX);

        for (int x = minX + 1; x < maxX; x++)
        {
            if (_gameGrid.GridObjects[x, shape1.gridY] != null) return false;
        }

        return true;
    }

    private void MatchShapes(Shape shape1, Shape shape2)
    {
        _gameGrid.GridObjects[shape1.gridX, shape1.gridY] = null;
        _gameGrid.GridObjects[shape2.gridX, shape2.gridY] = null;
        
        shape1.gameObject.SetActive(false);
        shape2.gameObject.SetActive(false);
    }
    
    private bool CheckRowColIntersection(List<Vector2> col1, List<Vector2> row2)
    {
        return col1.Any(v1 => row2.Contains(v1));
    }
}
