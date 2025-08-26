using UnityEngine;
using System.Collections;

public class UIWave : MonoBehaviour
{
    [SerializeField] private float _movementDistance;
    private Coroutine _coroutine;
    private Vector3 _targetPosition;

    public void MoveWave(int difference, float duration)
    {
        if (_coroutine != null)
        {
            transform.position = _targetPosition;
            StopCoroutine(_coroutine);
        }

        _coroutine = StartCoroutine(MoveWaveCoroutine(difference, duration));
    }

    private IEnumerator MoveWaveCoroutine(int difference, float duration)
    {
        Vector3 start = transform.position;
        Vector3 offset = Vector3.right * difference * _movementDistance;
        _targetPosition = start + offset;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out cubic
            t = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(start, _targetPosition, t);
            yield return null;
        }

        // Snap to target
        transform.position = _targetPosition;
        _coroutine = null;
    }
}