using System;
using UnityEngine;
using UnityEngine.UI;

public class UnlockShapeButton : MonoBehaviour
{
    [SerializeField] private CollectionShapeDisplay _shapeDisplay;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private PlayerCollection _playerCollection;
    [SerializeField] private CollectionManager _collectionManager;
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();

        if (_button == null) return;
        
        _button.onClick.AddListener(TryBuyShape);
    }

    private void TryBuyShape()
    {
        Shape shape = _shapeDisplay.CurrentShape;
        
        if (_playerData.CurrencyAmount < shape.Price) return;
        
        _playerData.CurrencyAmount -= shape.Price;
        _playerCollection.UnlockShape(shape);
        
        _collectionManager.ChangeSelectedShapeBorder(_shapeDisplay.Border);
        _playerCollection.EquipShape(shape);
        
        _shapeDisplay.IsUnlocked = true;
        _shapeDisplay.ShapeLockedPanel.SetActive(false);
    }
}
