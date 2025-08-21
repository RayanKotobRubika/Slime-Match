using System;
using System.Collections.Generic;
using UnityEngine;

public class Shape : GridObject
{
    public ShapeColor Color;
    
    private List<Vector3> _targetDestinations = new List<Vector3>();

    [SerializeField] private float _moveAnimationDuration = 2f;
    [SerializeField] private float _matchAnimationDuration = 1f;
    
    private float _moveDuration;
    private bool _isMoving = false;
    private float _movementTimer = 0f;
    private Shape _targetShape;

    // public void MoveToMatch(MatchData matchData)
    // {
    //     GetComponent<Collider>().enabled = false;
    //     
    //     Vector2Int lastAngle = new Vector2Int(GridX, GridY);
    //     
    //     if (matchData.Angle1 != Vector2.one * -1)
    //     {
    //         _targetDestinations.Add(CurrentGrid.GetPosWithCoords(matchData.Angle1.x, matchData.Angle1.y));
    //         lastAngle = new Vector2Int(matchData.Angle1.x, matchData.Angle1.y);
    //     }
    //
    //     if (matchData.Angle2 != Vector2.one * -1)
    //     {
    //         Vector2Int angle2Coords = new Vector2Int(matchData.Angle2.x, matchData.Angle2.y);
    //         lastAngle = new Vector2Int(matchData.Angle2.x, matchData.Angle2.y);
    //     }
    //     
    //     Vector2Int lastCellCoords = GetCellBefore(lastAngle, new Vector2Int(matchData.Shape2.GridX, matchData.Shape2.GridY));
    //     
    //     if (lastCellCoords != lastAngle)
    //         _targetDestinations.Add(CurrentGrid.GetPosWithCoords(lastCellCoords.x, lastCellCoords.y));
    // }

    private void Update()
    {
        if (!_isMoving) return;

        if (_targetDestinations.Count < 2)
        {
            _isMoving = false;
            Match();
            return;
        }
        
        if (_movementTimer == 0 && _targetDestinations.Count > 2) AnimationController.SetTrigger("Tr_Move");

        if (_movementTimer == 0 && _targetDestinations.Count == 2)
        {
            AnimationController.SetTrigger("Tr_Jump");
            AnimationController.speed = _matchAnimationDuration / _moveDuration;
            _targetShape.AnimationController.SetTrigger("Tr_Match");
            _targetShape.AnimationController.speed = _matchAnimationDuration / _moveDuration;
        }

        if (_movementTimer < _moveDuration)
        {
            _movementTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_movementTimer / _moveDuration);
            Vector3 direction = (_targetDestinations[1] - _targetDestinations[0]).normalized;
            Quaternion targetRot = Quaternion.LookRotation(direction, Vector3.up);
            transform.localRotation = targetRot;
            transform.localPosition = Vector3.Lerp(_targetDestinations[0], _targetDestinations[1], t);
        }
        else
        {
            Debug.Log("Removed :"+_targetDestinations[0]);
            _movementTimer = 0f;
            _targetDestinations.RemoveAt(0);
        }
    }

    public void MoveToMatch(MatchData matchData)
    {
        _targetDestinations = new List<Vector3>();
        
        foreach (Vector2Int coords in matchData.Path)
        {
            _targetDestinations.Add(CurrentGrid.GetPosWithCoords(coords.x, coords.y));
        }
        
        _isMoving = true;
        _moveDuration = matchData.TravelDuration;
        _movementTimer = 0f;
        AnimationController.speed = _moveAnimationDuration / _moveDuration;
        _targetShape = matchData.Shape2;
    }

    private void Match()
    {
        _targetShape.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
        
    private Vector2Int GetCellBefore(Vector2Int lastAngle, Vector2Int shape2)
    {
        int dRow = shape2.y - lastAngle.y;
        int dCol = shape2.x - lastAngle.x;

        int stepRow = dRow == 0 ? 0 : dRow / Mathf.Abs(dRow);
        int stepCol = dCol == 0 ? 0 : dCol / Mathf.Abs(dCol);

        return new Vector2Int(shape2.x - stepCol, shape2.y - stepRow);
    }
    
    public void ChangeAnimationSpeed(float value)
    {
        AnimationController.speed = value;
    }
}