using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private ShapeList _shapeList;
    [SerializeField] private ShapeColorData _colorMap;
    [SerializeField] private Image _shapeSprite;
    [SerializeField] private Image _loadingScreenColor;

    public void UpdateVisual()
    {
        Shape randomShape = _shapeList.Shapes[Random.Range(0, _shapeList.Shapes.Count)];
        _shapeSprite.sprite = randomShape.Sprite;
        _loadingScreenColor.color = _colorMap.GetBackgroundColor(randomShape.Color);
    }
}
