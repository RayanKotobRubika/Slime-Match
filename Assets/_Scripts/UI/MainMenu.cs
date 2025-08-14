using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Navigation Bar")] 
    [SerializeField] private Button _shopMenuButton;
    [SerializeField] private Button _playMenuButton;
    [SerializeField] private Button _collectionMenuButton;
    [SerializeField] private GameObject _selectorIndicator;
    [SerializeField] private float _iconScaleFactor = 1.25f;
    [SerializeField] private float _upMovementDistance = 50f;
    private Button _selectedButton;

    [Header("Main Menu Panels")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _playPanel;
    [SerializeField] private GameObject _collectionPanel;
    [SerializeField] private float _panelSize;
    private int _currentPanelIndex;

    private void Awake()
    {
        _selectedButton = _playMenuButton;
        _currentPanelIndex = 0;
    }

    private void Start()
    {
        _shopMenuButton.onClick.AddListener(() => SwitchPanel(_shopMenuButton, -1));
        _playMenuButton.onClick.AddListener(() => SwitchPanel(_playMenuButton,0));
        _collectionMenuButton.onClick.AddListener(() => SwitchPanel(_collectionMenuButton, 1));
        
        _currentPanelIndex = 0;
    }

    private void SwitchPanel(Button selectedButton, int index)
    {
        _selectedButton.transform.position -= Vector3.up * _upMovementDistance;
        _selectedButton.transform.localScale = Vector3.one;
        
        _selectedButton = selectedButton;
        _selectedButton.transform.position += Vector3.up * _upMovementDistance;
        _selectedButton.transform.localScale *= _iconScaleFactor;
        _selectorIndicator.transform.position = 
            _selectorIndicator.transform.position.y * Vector3.up + _selectedButton.transform.position.x * Vector3.right;

        MovePanels(index - _currentPanelIndex);
        
        _currentPanelIndex = index;
    }

    private void MovePanels(int difference)
    {
        _playPanel.GetComponent<RectTransform>().anchoredPosition += Vector2.right * difference * _panelSize;
        _shopPanel.GetComponent<RectTransform>().anchoredPosition += Vector2.right * difference * _panelSize;
        _collectionPanel.GetComponent<RectTransform>().anchoredPosition += Vector2.right * difference * _panelSize;
    }
}
