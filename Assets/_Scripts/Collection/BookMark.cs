using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookMark : MonoBehaviour
{
    [field: SerializeField] public ShapeColor Color { get; private set; }
    [SerializeField] private float _upOffset = 50f;
    [SerializeField] private float _upMoveTime = 0.15f;
    [SerializeField] private int _unlockLevel = 0;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private GameObject _lockPanel;
    [SerializeField] private TextMeshProUGUI _unlockLevelText;
    private Vector3 _originalPosition;
    private RectTransform _rectTransform;
    
    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _originalPosition = _rectTransform.anchoredPosition;
        _unlockLevelText.text = $"Lvl {_unlockLevel.ToString()}";
        _lockPanel.SetActive(_playerData.CurrentLevel < _unlockLevel);
    }

    public void SelectBookMark()
    {
        StartCoroutine(Move(_upOffset, _upMoveTime));
    }

    public void UnselectBookMark()
    {
        _rectTransform.anchoredPosition = _originalPosition;
    }
    
    public IEnumerator Move(float distance, float duration)
    {
        Vector3 startPos = _rectTransform.anchoredPosition;
        Vector3 endPos = startPos + new Vector3(0, distance, 0);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            _rectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        _rectTransform.anchoredPosition = endPos;
    }
}
