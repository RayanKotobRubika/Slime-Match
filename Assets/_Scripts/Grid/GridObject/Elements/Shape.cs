using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shape : GridObject
{
    public ShapeColor Color;
    
    private List<Vector3> _targetDestinations = new List<Vector3>();
    
    [SerializeField] private float _moveAnimationDuration = 2f;
    [SerializeField] private float _matchAnimationDuration = 1f;
    [SerializeField] private ParticleSystem _matchVFX;
    [SerializeField] private Vector3 _particleOffset;
    [SerializeField] private float _selectionScaleFactor = 1.1f;
    [SerializeField] private float _selectionScaleTime = 0.1f;
    
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField] public Sprite Sprite { get; private set; }
    [field: SerializeField] public ShapeType ShapeType { get; private set; }
    [field: SerializeField] public int Price { get; private set; }
    [field: SerializeField] public bool IsUnlocked { get; private set; }
    
    private float _moveDuration;
    private bool _isMoving = false;
    private float _movementTimer = 0f;
    private Shape _targetShape;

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
            Vector3 shapeVector = transform.localPosition - _targetShape.transform.localPosition;
            Quaternion targetShapeTargetRot = Quaternion.LookRotation(shapeVector, Vector3.up);
            _targetShape.transform.localRotation = targetShapeTargetRot;
            transform.localPosition = Vector3.Lerp(_targetDestinations[0], _targetDestinations[1], t);
        }
        else
        {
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
        
        GetComponent<Collider>().enabled = false;
        _targetShape.GetComponent<Collider>().enabled = false;
    }

    private void Match()
    {
        PlayVFX();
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

    private void PlayVFX()
    {
        Quaternion rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);
        ParticleSystem ps = Instantiate(_matchVFX, transform.position + _particleOffset, rotation);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }

    public void Select()
    {
        StartCoroutine(Scale(true));
    }

    public void Unselect()
    {
        transform.localScale = Vector3.one;
    }
    
    public IEnumerator Scale(bool playSound)
    {
        if (playSound) AudioManager.Instance.PlaySFX("Pop1");
        
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * _selectionScaleFactor;
        
        float elapsed = 0f;
        while (elapsed < _selectionScaleTime)
        {
            transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / _selectionScaleTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
    }
}