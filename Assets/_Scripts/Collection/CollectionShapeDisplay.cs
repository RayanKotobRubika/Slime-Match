using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionShapeDisplay : MonoBehaviour
{
    [field: SerializeField] public ShapeType Type { get; private set; }
    [SerializeField] private PlayerCollection _playerCollection;
    [SerializeField] private CollectionManager _collectionManager;
    [field: SerializeField] public TextMeshProUGUI ShapeName;
    [field: SerializeField] public Image ShapeBackgroundColor;
    [field: SerializeField] public Image ShapeSprite;
    [field: SerializeField] public TextMeshProUGUI ShapePrice;
    [field: SerializeField] public GameObject ShapePriceTag;
    [field: SerializeField] public bool IsUnlocked;
    [field: SerializeField] public GameObject ShapeLockedPanel;
    [field: SerializeField] public Image Border;
    public Shape CurrentShape { get; set; }
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();

        if (_button != null)
        {
            _button.onClick.AddListener(HandleClick);
        }
    }

    private void HandleClick()
    {
        if (CurrentShape == null) return;

        if (!IsUnlocked) return;
        
        _collectionManager.ChangeSelectedShapeBorder(Border);
        _playerCollection.ChangeShape(CurrentShape);
    }
}
