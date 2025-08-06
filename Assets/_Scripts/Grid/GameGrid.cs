using System;
using UnityEngine;

public class GameGrid : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private GameGridData _gridData;
    [SerializeField] private ShapeColorData _shapeColorData;
    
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
    [SerializeField] private GameObject _gridObjectsParent;
    [SerializeField] private GameObject _nullObjectsParent;
    [SerializeField] private Vector3 _gridObjectOffset;

    private void Start()
    {
        CopyGridData();
        
        GenerateGrid();
    }

    private void CopyGridData()
    {
        GridObjectsData = new GridObjectData[_gridData.Width, _gridData.Height];
        GridObjects = new GridObject[_gridData.Width, _gridData.Height];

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
                Vector3 pos = new Vector3((0.5f - _gridData.Width * 0.5f + y) * (_tileSpacing + _tileScale), 
                    0, 
                    (_gridData.Height * 0.5f - 0.5f - x) * (_tileSpacing + _tileScale));

                switch (GridObjectsData[x, y].Type)
                {
                    case GridObjectType.Null:
                        GridObjects[x,y] = GenerateNull(pos);
                        break;
                    case GridObjectType.Shape:
                        Instantiate(_gridData.TilePrefab, pos, Quaternion.identity, _tilesParent.transform);
                        GridObjects[x,y] = GenerateShape(pos, GridObjectsData[x, y]);
                        break;
                    case GridObjectType.Wall:
                        Instantiate(_gridData.TilePrefab, pos, Quaternion.identity, _tilesParent.transform);
                        GridObjects[x,y] = GenerateWall(pos);
                        break;
                    case GridObjectType.Glass:
                        Instantiate(_gridData.TilePrefab, pos, Quaternion.identity, _tilesParent.transform);
                        GridObjects[x,y] = GenerateGlass(pos, GridObjectsData[x, y]);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                GridObjects[x,y].gridX = x;
                GridObjects[x,y].gridY = y;
            }
        }
        
        transform.position += _gridOffset;
        transform.rotation = Quaternion.Euler(_gridXRot, 0, 0);
    }

    private GridObject GenerateNull(Vector3 pos)
    {
        GridObject gridObject = Instantiate(new GameObject("Null"), pos, Quaternion.identity, _nullObjectsParent.transform).AddComponent<GridObject>();
        return gridObject;
    }

    private Shape GenerateShape(Vector3 pos, GridObjectData data)
    {
        ShapeColor shapeColor = _gridData.AllowedShapeColors[data.AllowedShapeColorsIndex];
        
        Shape shape = Instantiate(_gridData.AllowedShapes[data.AllowedShapesIndex], 
            pos + _gridObjectOffset, Quaternion.identity, _gridObjectsParent.transform);

        shape.Color = shapeColor;
        
        if (!shape.TryGetComponent(out MeshRenderer shapeMeshRenderer)) return shape;
        
        Material[] mats = shapeMeshRenderer.materials;
        mats[0] = _gridData.ColorMap.GetMaterial(shapeColor);
        shapeMeshRenderer.materials = mats;

        return shape;
    }

    private Wall GenerateWall(Vector3 pos)
    {
        return Instantiate(_gridData.WallPrefab, 
            pos + _gridObjectOffset, Quaternion.identity, _gridObjectsParent.transform);
    }

    private Glass GenerateGlass(Vector3 pos, GridObjectData data)
    {
        Glass glass = Instantiate(_gridData.GlassPrefab, 
            pos + _gridObjectOffset, Quaternion.identity, _gridObjectsParent.transform);
        
        glass.Solidity = data.Solidity;
        
        ShapeColor shapeColor = _gridData.AllowedShapeColors[data.AllowedShapeColorsIndex];
        
        Shape shape = Instantiate(_gridData.AllowedShapes[data.AllowedShapesIndex], 
            pos + _gridObjectOffset, Quaternion.identity, _gridObjectsParent.transform);

        shape.Color = shapeColor;

        if (shape.TryGetComponent(out MeshRenderer shapeMeshRenderer))
        {
            Material[] mats = shapeMeshRenderer.materials;
            mats[0] = _gridData.ColorMap.GetMaterial(shapeColor);
            shapeMeshRenderer.materials = mats;
        }
        
        glass.InnerShape = shape;

        return glass;
    }
}