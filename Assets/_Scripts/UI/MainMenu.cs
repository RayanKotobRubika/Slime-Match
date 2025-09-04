using System;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private float _slideDuration = 0.2f;
    private int _currentPanelIndex;
    private Coroutine _panelSwipeCoroutine;
    
    [Header("Waves")]
    [SerializeField] private List<UIWave> _waves;

    private void Awake()
    {
        _selectedButton = _playMenuButton;
        _currentPanelIndex = 0;
    }

    private void Start()
    {
        AudioManager.Instance.PlayMusic("Musique_Menu");
        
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

    public void MovePanels(int difference)
    {
        if (_panelSwipeCoroutine != null)
        {
            SnapToTarget();
            StopCoroutine(_panelSwipeCoroutine);
        }

        foreach (UIWave wave in _waves)
        {
            wave.MoveWave(-difference, _slideDuration);
        }
        _panelSwipeCoroutine = StartCoroutine(MovePanelsOverTime(difference, _slideDuration));
    }

    private IEnumerator MovePanelsOverTime(int difference, float duration)
    {
        RectTransform play = _playPanel.GetComponent<RectTransform>();
        RectTransform shop = _shopPanel.GetComponent<RectTransform>();
        RectTransform collection = _collectionPanel.GetComponent<RectTransform>();

        Vector2 startPlay = play.anchoredPosition;
        Vector2 startShop = shop.anchoredPosition;
        Vector2 startCollection = collection.anchoredPosition;

        Vector2 offset = Vector2.right * difference * _panelSize;

        Vector2 targetPlay = startPlay - offset;
        Vector2 targetShop = startShop - offset;
        Vector2 targetCollection = startCollection - offset;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out cubic
            t = 1f - Mathf.Pow(1f - t, 3f);

            play.anchoredPosition = Vector2.Lerp(startPlay, targetPlay, t);
            shop.anchoredPosition = Vector2.Lerp(startShop, targetShop, t);
            collection.anchoredPosition = Vector2.Lerp(startCollection, targetCollection, t);

            yield return null;
        }

        // Snap to targets at the end
        play.anchoredPosition = targetPlay;
        shop.anchoredPosition = targetShop;
        collection.anchoredPosition = targetCollection;

        _panelSwipeCoroutine = null;
    }

    private void SnapToTarget()
    {
        // Snap all panels to their last target before starting a new move
        RectTransform play = _playPanel.GetComponent<RectTransform>();
        RectTransform shop = _shopPanel.GetComponent<RectTransform>();
        RectTransform collection = _collectionPanel.GetComponent<RectTransform>();

        // The target is always aligned to multiples of panel size
        float roundedX = Mathf.Round(play.anchoredPosition.x / _panelSize) * _panelSize;
        float roundedY = play.anchoredPosition.y; // keep Y unchanged
        play.anchoredPosition = new Vector2(roundedX, roundedY);

        roundedX = Mathf.Round(shop.anchoredPosition.x / _panelSize) * _panelSize;
        roundedY = shop.anchoredPosition.y;
        shop.anchoredPosition = new Vector2(roundedX, roundedY);

        roundedX = Mathf.Round(collection.anchoredPosition.x / _panelSize) * _panelSize;
        roundedY = collection.anchoredPosition.y;
        collection.anchoredPosition = new Vector2(roundedX, roundedY);
    }
}
