using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;

public class MatchManager : MonoBehaviour
{
    [SerializeField] private GameGrid _gameGrid;
    
    [SerializeField] private InputReader _input;

    [SerializeField] private float _shapeTravelDuration;
    
    [SerializeField] private TimeManager _timeManager;

    private Shape _selectedShape = null;
    private int _currentMatchPossibilities = 0;
    
    public MatchData LastMatchData { get; private set; }
    
    private void Start()
    {
        _input.OnTouchBegan += OnTouch;
        _input.EnablePlayerActions();
    }

    private void OnDestroy()
    {
        _input.OnTouchBegan -= OnTouch;
    }

    private void OnTouch(Vector2 touchPosition)
    {
        TrySelectShape(touchPosition);
    }

    private void TrySelectShape(Vector2 touchPosition)
    {
        Ray ray = GridCamera.Instance.Cam.ScreenPointToRay(touchPosition);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        
        if (!hit.collider.TryGetComponent<Shape>(out Shape shape)) return;

        if (_selectedShape == null || _selectedShape.Color != shape.Color || _selectedShape == shape)
        {
            if (_selectedShape != null) _selectedShape.Unselect();
            _selectedShape = shape;
            _selectedShape.Select();
        }
        else
        {
            TryMatchShapes(shape);
        }
    }

    private void TryMatchShapes(Shape shape2)
    {
        Shape shape1 = _selectedShape;
        
        LastMatchData = new MatchData();

        if (shape1.Color != shape2.Color) return;

        // Checks if shapes are on the same Row / Column
        if (IsLineFree(shape1.Coords, shape2.Coords))
        {
            MatchShapes(shape1, shape2);
            return;
        }

        List<Vector2Int> shape1Col = GetFreeCellsInColumn(shape1);
        List<Vector2Int> shape1Row = GetFreeCellsInRow(shape1);
        
        List<Vector2Int> shape2Col = GetFreeCellsInColumn(shape2);
        List<Vector2Int> shape2Row = GetFreeCellsInRow(shape2);
        
        // Checks for a single angle path between the shapes
        if (CheckRowColIntersection(shape1Col, shape2Row))
        {
            MatchShapes(shape1, shape2);
            return;
        }

        if (CheckRowColIntersection(shape2Col, shape1Row))
        {
            MatchShapes(shape1, shape2);
            return;
        }
        
        // Checks for "inner" connections between the shapes
        if (CheckInnerPaths(shape1Col, shape2Col, shape1Row, shape2Row, shape1, shape2))
        {
            MatchShapes(shape1, shape2);
            return;
        }
        
        // Checks for "outer" connections between the shapes
        if (CheckOuterPaths(shape1Col, shape2Col, shape1Row, shape2Row, shape1, shape2))
        {
            MatchShapes(shape1, shape2);
            return;
        }
        
        if (_selectedShape != null) _selectedShape.Unselect();
        _selectedShape = null;
    }
    
    private bool CheckMatchPossibility(Shape shape1, Shape shape2)
    {
        if (shape1.Color != shape2.Color) return false;

        // Checks if shapes are on the same Row / Column
        if (IsLineFree(shape1.Coords, shape2.Coords)) return true;

        List<Vector2Int> shape1Col = GetFreeCellsInColumn(shape1);
        List<Vector2Int> shape1Row = GetFreeCellsInRow(shape1);
        
        List<Vector2Int> shape2Col = GetFreeCellsInColumn(shape2);
        List<Vector2Int> shape2Row = GetFreeCellsInRow(shape2);
        
        // Checks for a single angle path between the shapes
        if (CheckRowColIntersection(shape1Col, shape2Row)) return true;
        if (CheckRowColIntersection(shape2Col, shape1Row)) return true;
        
        // Checks for "inner" connections between the shapes
        if (CheckInnerPaths(shape1Col, shape2Col, shape1Row, shape2Row, shape1, shape2)) return true;
        
        // Checks for "outer" connections between the shapes
        if (CheckOuterPaths(shape1Col, shape2Col, shape1Row, shape2Row, shape1, shape2)) return true;

        return false;
    }

    private List<Vector2Int> GetFreeCellsInColumn(Shape shape)
    {
        List<Vector2Int> freeCells = new List<Vector2Int> { new Vector2Int(shape.GridX, shape.GridY) };

        for (int x = shape.GridX - 1; x >= 0; x--)
        {
            if (_gameGrid.GridObjects[x, shape.GridY] != null && _gameGrid.GridObjects[x, shape.GridY].Type != GridObjectType.Null) break;
                
            freeCells.Insert(0, new Vector2Int(x, shape.GridY));
        }
        
        for (int x = shape.GridX + 1; x < _gameGrid.GridObjects.GetLength(0); x++)
        {
            if (_gameGrid.GridObjects[x, shape.GridY] != null && _gameGrid.GridObjects[x, shape.GridY].Type != GridObjectType.Null) break;
                
            freeCells.Add(new Vector2Int(x, shape.GridY));
        }

        return freeCells;
    }
    
    private List<Vector2Int> GetFreeCellsInRow(Shape shape)
    {
        List<Vector2Int> freeCells = new List<Vector2Int> { new Vector2Int(shape.GridX, shape.GridY) };
        
        for (int y = shape.GridY - 1; y >= 0; y--)
        {
            if (_gameGrid.GridObjects[shape.GridX, y] != null && _gameGrid.GridObjects[shape.GridX, y].Type != GridObjectType.Null) break;
                
            freeCells.Insert(0, new Vector2Int(shape.GridX, y));
        }
        
        for (int y = shape.GridY + 1; y < _gameGrid.GridObjects.GetLength(1); y++)
        {
            if (_gameGrid.GridObjects[shape.GridX, y] != null && _gameGrid.GridObjects[shape.GridX, y].Type != GridObjectType.Null) break;
                
            freeCells.Insert(0, new Vector2Int(shape.GridX, y));
        }

        return freeCells;
    }

    private bool IsLineFree(Vector2Int cell1, Vector2Int cell2)
    {
        if (cell1.x == cell2.x)
        {
            int minY = Math.Min(cell1.y, cell2.y);
            int maxY = Math.Max(cell1.y, cell2.y);

            for (int y = minY + 1; y < maxY; y++)
            {
                if (_gameGrid.GridObjects[cell1.x, y] != null && _gameGrid.GridObjects[cell1.x, y].Type != GridObjectType.Null)
                    return false;
            }

            return true;
        }
        if (cell1.y == cell2.y)
        {
            int minX = Math.Min(cell1.x, cell2.x);
            int maxX = Math.Max(cell1.x, cell2.x);

            for (int x = minX + 1; x < maxX; x++)
            {
                if (_gameGrid.GridObjects[x, cell1.y] != null && _gameGrid.GridObjects[x, cell1.y].Type != GridObjectType.Null)
                    return false;
            }

            return true;
        }
        
        return false;
    }
    
    private bool CheckRowColIntersection(List<Vector2Int> col1, List<Vector2Int> row2)
    {
        foreach (Vector2Int cell in col1.Where(row2.Contains))
        {
            LastMatchData.Angle1 = cell;
            return true;
        }

        return false;
    }

    private bool CheckInnerPaths(List<Vector2Int> col1, List<Vector2Int> col2, List<Vector2Int> row1, 
        List<Vector2Int> row2, Shape shape1, Shape shape2)
    {
        // Check for inner x allowed coords
        int minX = Math.Min(shape1.GridX, shape2.GridX) + 1;
        int maxX = Math.Max(shape1.GridX, shape2.GridX);

        for (int x = minX; x < maxX; x++)
        {
            if (!TryGetCommonX(col1, col2, x, out Vector2Int p1, out Vector2Int p2)) continue;

            if (!IsLineFree(p1, p2)) continue;
            
            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }
        
        // Check for inner y allowed coords
        int minY = Math.Min(shape1.GridY, shape2.GridY) + 1;
        int maxY = Math.Max(shape1.GridY, shape2.GridY);

        for (int y = minY; y < maxY; y++)
        {
            if (!TryGetCommonY(row1, row2, y, out Vector2Int p1, out Vector2Int p2)) continue;

            if (!IsLineFree(p1, p2)) continue;
            
            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }
        
        return false;
    }

    private bool CheckOuterPaths(List<Vector2Int> col1, List<Vector2Int> col2, List<Vector2Int> row1,
        List<Vector2Int> row2, Shape shape1, Shape shape2)
    {
        
        // Check for outer x allowed coords
        int minX = Math.Min(shape1.GridX, shape2.GridX);
        int maxX = Math.Max(shape1.GridX, shape2.GridX);

        // Loop before minX
        for (int x = minX - 1; x >= 0; x--)
        {
            if (!TryGetCommonX(col1, col2, x, out Vector2Int p1, out Vector2Int p2)) continue;
            if (!IsLineFree(p1, p2)) continue;

            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }

        // Loop after maxX
        for (int x = maxX + 1; x < _gameGrid.GridObjects.GetLength(0); x++)
        {
            if (!TryGetCommonX(col1, col2, x, out Vector2Int p1, out Vector2Int p2)) continue;
            if (!IsLineFree(p1, p2)) continue;

            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }
        
        // Check for inner y allowed coords
        int minY = Math.Min(shape1.GridY, shape2.GridY);
        int maxY = Math.Max(shape1.GridY, shape2.GridY);

        // Loop before minY
        for (int y = minY -1; y >= 0; y--)
        {
            if (!TryGetCommonY(row1, row2, y, out Vector2Int p1, out Vector2Int p2)) continue;
            if (!IsLineFree(p1, p2)) continue;

            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }

        // Loop after maxY
        for (int y = maxY + 1; y < _gameGrid.GridObjects.GetLength(1); y++)
        {
            if (!TryGetCommonY(row1, row2, y, out Vector2Int p1, out Vector2Int p2)) continue;
            if (!IsLineFree(p1, p2)) continue;

            LastMatchData.Angle1 = p1;
            LastMatchData.Angle2 = p2;
            return true;
        }

        
        return false;
    }
    
    private bool TryGetCommonX(List<Vector2Int> array1, List<Vector2Int> array2, int x, out Vector2Int a, out Vector2Int b)
    {
        a = array1.FirstOrDefault(v => v.x == x);
        b = array2.FirstOrDefault(v => v.x == x);

        return array1.Any(v => v.x == x) && array2.Any(v => v.x == x);
    }
    
    private bool TryGetCommonY(List<Vector2Int> array1, List<Vector2Int> array2, int y, out Vector2Int a, out Vector2Int b)
    {
        a = array1.FirstOrDefault(v => v.y == y);
        b = array2.FirstOrDefault(v => v.y == y);

        return array1.Any(v => v.y == y) && array2.Any(v => v.y == y);
    }
    
    private void MatchShapes(Shape shape1, Shape shape2)
    {
        BreakAdjacentGlass(shape1, shape2);
        _gameGrid.CheckForBrokenGlass();
        
        _gameGrid.GridObjects[shape1.GridX, shape1.GridY] = null;
        _gameGrid.GridObjects[shape2.GridX, shape2.GridY] = null;
        
        LastMatchData.Shape1 = shape1;
        LastMatchData.Shape2 = shape2;

        LastMatchData.TravelDuration = _shapeTravelDuration;
        
        LastMatchData.GetPath();
        
        shape1.MoveToMatch(LastMatchData);
        
        AudioManager.Instance.PlaySFX("Match");
        _timeManager.AddBonusTime();
        
        if (_selectedShape != null) _selectedShape.Unselect();
        _selectedShape = null;
        
        CheckGridPossibilities();
    }

    private void BreakAdjacentGlass(Shape shape1, Shape shape2)
    {
        if (_gameGrid.GridObjects[shape1.GridX + 1, shape1.GridY] != null)
            if (_gameGrid.GridObjects[shape1.GridX + 1, shape1.GridY].TryGetComponent<Glass>(out Glass rightGlass1)) rightGlass1.HitGlass();
        
        if (_gameGrid.GridObjects[shape1.GridX - 1, shape1.GridY] != null)
            if (_gameGrid.GridObjects[shape1.GridX - 1, shape1.GridY].TryGetComponent<Glass>(out Glass leftGlass1)) leftGlass1.HitGlass();
        
        if (_gameGrid.GridObjects[shape1.GridX, shape1.GridY + 1] != null)
            if (_gameGrid.GridObjects[shape1.GridX, shape1.GridY + 1].TryGetComponent<Glass>(out Glass bottomGlass1)) bottomGlass1.HitGlass();
        
        if (_gameGrid.GridObjects[shape1.GridX, shape1.GridY - 1] != null)
            if (_gameGrid.GridObjects[shape1.GridX, shape1.GridY - 1].TryGetComponent<Glass>(out Glass topGlass1)) topGlass1.HitGlass();
        
        if (_gameGrid.GridObjects[shape2.GridX + 1, shape2.GridY] != null)
            if (_gameGrid.GridObjects[shape2.GridX + 1, shape2.GridY].TryGetComponent<Glass>(out Glass rightGlass2)) rightGlass2.HitGlass();
        
        if (_gameGrid.GridObjects[shape2.GridX - 1, shape2.GridY] != null)
            if (_gameGrid.GridObjects[shape2.GridX - 1, shape2.GridY].TryGetComponent<Glass>(out Glass leftGlass2)) leftGlass2.HitGlass();
        
        if (_gameGrid.GridObjects[shape2.GridX, shape2.GridY + 1] != null)
            if (_gameGrid.GridObjects[shape2.GridX, shape2.GridY + 1].TryGetComponent<Glass>(out Glass bottomGlass2)) bottomGlass2.HitGlass();
        
        if (_gameGrid.GridObjects[shape2.GridX, shape2.GridY - 1] != null)
            if (_gameGrid.GridObjects[shape2.GridX, shape2.GridY - 1].TryGetComponent<Glass>(out Glass topGlass2)) topGlass2.HitGlass();
    }

    private void CheckGridPossibilities()
    {
        Dictionary<ShapeColor, List<Shape>> shapeColorsDictionary = new Dictionary<ShapeColor, List<Shape>>();

        foreach (ShapeColor color in Enum.GetValues(typeof(ShapeColor)))
        {
            shapeColorsDictionary[color] = new List<Shape>();
        }

        bool isShapeRemaining = false;
        
        for (int x = 0; x < _gameGrid.GridObjects.GetLength(0); x++)
        {
            for (int y = 0; y < _gameGrid.GridObjects.GetLength(1); y++)
            {
                if (_gameGrid.GridObjects[x, y] == null) continue;
                
                if (!_gameGrid.GridObjects[x, y].gameObject.TryGetComponent<Shape>(out Shape shape)) continue;

                shapeColorsDictionary[shape.Color].Add(shape);
                isShapeRemaining = true;
            }
        }

        if (!isShapeRemaining)
        {
            GameManager.Instance.WinGame();
            return;
        }
        
        _currentMatchPossibilities = shapeColorsDictionary
            .Sum(shapeList => 
                shapeList.Value
                    .Sum(shape1 => 
                        shapeList.Value
                            .Where(shape2 => shape1 != shape2)
                            .Count(shape2 => CheckMatchPossibility(shape1, shape2))
                    )
            );

        if (_currentMatchPossibilities == 0) _gameGrid.ShuffleGrid();
        else return;
        
        CheckGridPossibilities();
    }
    
    public void MatchFirstFoundPair()
    {
        Dictionary<ShapeColor, List<Shape>> shapeColorsDictionary = new Dictionary<ShapeColor, List<Shape>>();

        foreach (ShapeColor color in Enum.GetValues(typeof(ShapeColor)))
        {
            shapeColorsDictionary[color] = new List<Shape>();
        }

        for (int x = 0; x < _gameGrid.GridObjects.GetLength(0); x++)
        {
            for (int y = 0; y < _gameGrid.GridObjects.GetLength(1); y++)
            {
                if (_gameGrid.GridObjects[x, y] == null) continue;
                if (!_gameGrid.GridObjects[x, y].gameObject.TryGetComponent<Shape>(out Shape shape)) continue;

                shapeColorsDictionary[shape.Color].Add(shape);
            }
        }

        foreach (List<Shape> shapeList in shapeColorsDictionary.Values)
        {
            for (int i = 0; i < shapeList.Count; i++)
            {
                for (int j = i + 1; j < shapeList.Count; j++)
                {
                    LastMatchData = new MatchData();
                    
                    if (!CheckMatchPossibility(shapeList[i], shapeList[j])) continue;
                    
                    MatchShapes(shapeList[i], shapeList[j]);
                    return;
                }
            }
        }
    }
}