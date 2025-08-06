using System;
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    [SerializeField] private Camera _gridCamera;
    [SerializeField] private GameGrid _gameGrid;
    
    [SerializeField] private InputReader _input;

    private Shape _savedShape = null;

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

        if (_savedShape == null)
        {
            _savedShape = shape;
        }
        else
        {
            if (_savedShape == shape)
                _savedShape = null;
            else
                TryMatchShapes(shape);
        }
    }

    private void TryMatchShapes(Shape shape)
    {
        Shape shape1 = _savedShape;
        Shape shape2 = shape;
        
        _savedShape = null;
        
        MatchShapes(shape1, shape2);
    }

    private void MatchShapes(Shape shape1, Shape shape2)
    {
        _gameGrid.GridObjects[shape1.gridX, shape1.gridY] = null;
        _gameGrid.GridObjects[shape2.gridX, shape2.gridY] = null;
        
        shape1.gameObject.SetActive(false);
        shape2.gameObject.SetActive(false);
    }
}
