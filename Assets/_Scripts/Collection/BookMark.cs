using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BookMark : MonoBehaviour
{
    [field: SerializeField] public ShapeColor Color { get; private set; }
    [SerializeField] private float _upOffset = 50f;
    [SerializeField] private float _upMoveTime = 0.15f;
    private Button _button;
    private RectTransform _rectTransform;
    
    private void Awake()
    {
        _button = GetComponent<Button>();
        _rectTransform = GetComponent<RectTransform>();
        
        if (_button == null) return;
    }

    public void SelectBookMark()
    {
        StartCoroutine(Move(_upOffset, _upMoveTime));
    }

    public void UnselectBookMark()
    {
        StartCoroutine(Move(-_upOffset, _upMoveTime));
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
