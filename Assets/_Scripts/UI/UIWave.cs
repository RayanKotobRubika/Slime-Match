using UnityEngine;
using System.Collections;

public class UIWave : MonoBehaviour
{
    [SerializeField] private float _movementDistance;
    private Coroutine _coroutine;
    private Vector2 _targetPosition;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    public void MoveWave(int difference, float duration)
    {
        if (_coroutine != null)
        {
            _rectTransform.anchoredPosition = _targetPosition;
            StopCoroutine(_coroutine);
        }

        _coroutine = StartCoroutine(MoveWaveCoroutine(difference, duration));
    }

    private IEnumerator MoveWaveCoroutine(int difference, float duration)
    {
        Vector2 start = _rectTransform.anchoredPosition;
        Vector2 offset = Vector2.right * difference * _movementDistance;
        _targetPosition = start + offset;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out cubic
            t = 1f - Mathf.Pow(1f - t, 3f);

            _rectTransform.anchoredPosition = Vector2.Lerp(start, _targetPosition, t);
            yield return null;
        }

        _rectTransform.anchoredPosition = _targetPosition;
        _coroutine = null;
    }
}