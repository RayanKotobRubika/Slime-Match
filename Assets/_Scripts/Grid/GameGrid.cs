using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Random = Unity.Mathematics.Random;

public class GameGrid : MonoBehaviour
{
    [Header("Data")] 
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private ShapeColorData _shapeColorData;
    [SerializeField] private PlayerCollection _playerCollection;
    [SerializeField] private GameGridData _gridData;
    
    public GridObjectData[,] GridObjectsData { get; private set; }
    
    public GridObject[,] GridObjects { get; private set; }

    [Header("Grid Transform")] 
    [SerializeField] private float _gridXRot = -75f;
    [SerializeField] private Vector3 _gridOffset;
    
    [Header("Tile Layout")]
    [SerializeField] private GameObject _tilesParent;
    [SerializeField] private float _tileScale;
    [SerializeField] private float _tileSpacing;

    [Header("Grid Objects Layout")] 
    [SerializeField] protected GridObject nullObjectPrefab;
    [SerializeField] protected GameObject gridObjectsParent;
    [SerializeField] protected GameObject nullObjectsParent;
    [SerializeField] private Vector3 _gridObjectOffset;

    protected virtual void Awake()
    {
        _gridData = _playerData.Levels[_playerData.CurrentLevel];
    }

    protected virtual void Start()
    {
        CopyGridData();
        
        GenerateGrid();
    }

    private void CopyGridData()
    {
        AudioManager.Instance.PlayMusic("Musique_InGame");
        
        GridObjectsData = new GridObjectData[_gridData.Height, _gridData.Width];
        GridObjects = new GridObject[_gridData.Height, _gridData.Width];

        for (int x = 0; x < _gridData.Height; x++)
        {
            for (int y = 0; y < _gridData.Width; y++)
            {
                GridObjectsData[x, y] = new GridObjectData(_gridData.GridData[x * _gridData.Width + y]);
            }
        }
    }
    
    private void GenerateGrid()
    {
        for (int x = 0; x < _gridData.Height; x++)
        {
            for (int y = 0; y < _gridData.Width; y++)
            {
                Vector3 pos = GetPosWithCoords(x, y);

                switch (GridObjectsData[x, y].Type)
                {
                    case GridObjectType.Null:
                        GridObjects[x,y] = GenerateNull(pos);
                        break;
                    case GridObjectType.Shape:
                        Instantiate(_gridData.TilePrefab, pos - _gridObjectOffset, Quaternion.identity, _tilesParent.transform);
                        GridObjects[x,y] = GenerateShape(pos, GridObjectsData[x, y]);
                        break;
                    case GridObjectType.Wall:
                        GridObjects[x,y] = GenerateWall(pos);
                        break;
                    case GridObjectType.Glass:
                        Instantiate(_gridData.TilePrefab, pos - _gridObjectOffset, Quaternion.identity, _tilesParent.transform);
                        GridObjects[x,y] = GenerateGlass(pos, GridObjectsData[x, y]);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                GridObjects[x,y].GridX = x;
                GridObjects[x,y].GridY = y;
                GridObjects[x,y].CurrentGrid = this;
            }
        }
        
        transform.position += _gridOffset;
        transform.rotation = Quaternion.Euler(_gridXRot, 0, 0);
    }

    public Vector3 GetPosWithCoords(int x, int y)
    {
        Vector3 pos = new Vector3((0.5f - _gridData.Width * 0.5f + y) * (_tileSpacing + _tileScale),
            0,
            (_gridData.Height * 0.5f - 0.5f - x) * (_tileSpacing + _tileScale));
        return pos + _gridObjectOffset;
    }

    private GridObject GenerateNull(Vector3 pos)
    {
        GridObject gridObject = Instantiate(nullObjectPrefab, pos, Quaternion.identity, nullObjectsParent.transform);
        gridObject.Type = GridObjectType.Null;
        return gridObject;
    }

    private Shape GenerateShape(Vector3 pos, GridObjectData data)
    {
        ShapeColor shapeColor = _gridData.AllowedShapeColors[data.AllowedShapeColorsIndex];
        Shape currentShape = _playerCollection.GetShape(shapeColor);
        
        Shape shape = Instantiate(currentShape, 
            pos, currentShape.transform.rotation, gridObjectsParent.transform);

        shape.Type = GridObjectType.Shape;

        return shape;
    }

    private Wall GenerateWall(Vector3 pos)
    {
        Wall wall = Instantiate(_gridData.WallPrefab, 
            pos - _gridObjectOffset, Quaternion.identity, gridObjectsParent.transform);
        wall.Type = GridObjectType.Wall;
        return wall;
    }

    private Glass GenerateGlass(Vector3 pos, GridObjectData data)
    {
        Glass glass = Instantiate(_gridData.GlassPrefab, 
            pos - Vector3.up * 0.25f, Quaternion.identity, gridObjectsParent.transform);
        
        glass.Type = GridObjectType.Glass;
        glass.Solidity = data.Solidity;
        
        ShapeColor shapeColor = _gridData.AllowedShapeColors[data.AllowedShapeColorsIndex];
        Shape currentShape = _playerCollection.GetShape(shapeColor);
        
        Shape shape = Instantiate(currentShape, 
            pos, currentShape.transform.rotation, gridObjectsParent.transform);

        shape.Type = GridObjectType.Shape;
        
        glass.InnerShape = shape;

        return glass;
    }

    public void CheckForBrokenGlass()
    {
        for (int x = 0; x < _gridData.Height; x++)
        {
            for (int y = 0; y < _gridData.Width; y++)
            {
                if (GridObjects[x, y] == null) continue;
                
                if (!GridObjects[x, y].gameObject.TryGetComponent<Glass>(out Glass glass)) continue;

                if (glass.Solidity > 0) continue;
                
                GridObjects[x, y] = glass.BreakGlass();
                GridObjects[x, y].CurrentGrid = this;
                
                Destroy(glass.gameObject);
            }
        }
    }

    public void ShuffleGrid()
    {
        Debug.Log("Shuffling...");
        
        List<Vector2Int> movablePositions = new List<Vector2Int>();
        List<GridObject> movableObjects = new List<GridObject>();

        int rows = GridObjects.GetLength(0);
        int cols = GridObjects.GetLength(1);

        // Storing objects in temp lists
        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < cols; y++)
            {
                var obj = GridObjects[x, y];
                if (obj == null || obj is Shape || obj is Glass)
                {
                    movablePositions.Add(new Vector2Int(x, y));
                    movableObjects.Add(obj);
                }
            }
        }

        // Shuffle handling
        for (int i = movableObjects.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (movableObjects[i], movableObjects[j]) = (movableObjects[j], movableObjects[i]);
        }

        // Positioning and coordinates update
        for (int i = 0; i < movablePositions.Count; i++)
        {
            Vector2Int pos = movablePositions[i];
            GridObject obj = movableObjects[i];
            GridObjects[pos.x, pos.y] = obj;

            if (obj == null) continue;
            Vector3 localPos = new Vector3(
                (0.5f - _gridData.Width * 0.5f + pos.y) * (_tileSpacing + _tileScale),
                0,
                (_gridData.Height * 0.5f - 0.5f - pos.x) * (_tileSpacing + _tileScale)
            );

            Vector3 offset = (obj is GridObject && !(obj is null)) ? _gridObjectOffset : Vector3.zero;

            obj.transform.localPosition = localPos + offset;
            obj.GridX = pos.x;
            obj.GridY = pos.y;

            if (obj is not Glass glass || glass.InnerShape == null) continue;

            obj.transform.localPosition -= Vector3.up * 0.25f;
            // Glass inner shape handling
            glass.InnerShape.transform.localPosition = localPos + offset;
            glass.InnerShape.GridX = pos.x;
            glass.InnerShape.GridY = pos.y;
        }
        
        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < cols; y++)
            {
                if (GridObjects[x, y] is not Glass glass) continue;
                
                int solidity = 0;

                if (x > 0 && GridObjects[x - 1, y] is Shape) solidity++;
                if (x < rows - 1 && GridObjects[x + 1, y] is Shape) solidity++;
                if (y > 0 && GridObjects[x, y - 1] is Shape) solidity++;
                if (y < cols - 1 && GridObjects[x, y + 1] is Shape) solidity++;

                glass.Solidity = solidity;
                glass.UpdateVisual();
            }
        }
        
        Debug.Log("Shuffled !");
    }
}