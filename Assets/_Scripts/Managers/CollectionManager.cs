using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CollectionManager : MonoBehaviour
{
    [SerializeField] private BookMark _selectedBookMark;
    [SerializeField] private List<BookMark> _bookMarks;
    [SerializeField] private ShapeList _shapeList;
    [SerializeField] private ShapeColorData _colorMap;
    [SerializeField] private List<CollectionShapeDisplay> _shapeDisplays;
    [SerializeField] private PlayerCollection _playerCollection;
    [SerializeField] private Material _selectedMaterial;
    private Image _selectedShapeBorder = null;

    private void Start()
    {
        ChangeColorPage(_selectedBookMark);
    }

    public void ChangeColorPage(BookMark bookMark)
    {
        foreach (BookMark currentBookMark in _bookMarks)
        {
            currentBookMark.UnselectBookMark();
        }
        _selectedBookMark = bookMark;
        if (_selectedBookMark != null) _selectedBookMark.SelectBookMark();
        
        List<Shape> shapes = _shapeList.GetShapesOfColor(_selectedBookMark.Color);

        foreach (CollectionShapeDisplay shapeDisplay in _shapeDisplays)
        {
            Shape currentShape = shapes.FirstOrDefault(shape2 => shape2.ShapeType == shapeDisplay.Type);
            
            if (currentShape == null) continue;
            
            shapeDisplay.CurrentShape = currentShape;
            shapeDisplay.ShapeName.text = currentShape.Name;
            shapeDisplay.ShapeBackgroundColor.color = _colorMap.GetBackgroundColor(currentShape.Color);
            shapeDisplay.ShapeSprite.sprite = currentShape.Sprite;
            shapeDisplay.ShapePrice.text = currentShape.Price.ToString();
            shapeDisplay.IsUnlocked = _playerCollection.IsShapeUnlocked(currentShape);
            shapeDisplay.ShapePriceTag.SetActive(!shapeDisplay.IsUnlocked);
            shapeDisplay.ShapeLockedPanel.SetActive(!shapeDisplay.IsUnlocked);
            if (_playerCollection.IsShapeEquipped(currentShape)) 
                ChangeSelectedShapeBorder(shapeDisplay.Border);
        }
    }

    public void ChangeSelectedShapeBorder(Image selectedShapeBorder)
    {
        if (_selectedShapeBorder != null) _selectedShapeBorder.material = null;
        _selectedShapeBorder = selectedShapeBorder;
        _selectedShapeBorder.material = _selectedMaterial;
    }
}
