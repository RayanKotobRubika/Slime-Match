using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class WinScreen : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image _panel;
    [SerializeField] private RectTransform _winText;
    [SerializeField] private RectTransform _levelPassedText;
    [SerializeField] private RectTransform _currency;
    [SerializeField] private RectTransform _nextButton;
    [SerializeField] private RectTransform _menuButton;

    [Header("Timing")]
    [SerializeField] private float _initialDelay = 0.5f;
    [SerializeField] private float _fadeDuration = 1f;
    [SerializeField] private float _scaleDuration = 0.5f;
    
    [Header("Alpha")]
    [SerializeField] private float _targetBlurAlpha = 1f;

    private void OnEnable()
    {
        SetAlpha(_panel, 0f);
        _winText.localScale = Vector3.zero;
        _levelPassedText.localScale = Vector3.zero;
        _currency.localScale = Vector3.zero;
        _nextButton.localScale = Vector3.zero;
        _menuButton.localScale = Vector3.zero;

        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(_initialDelay);

        yield return StartCoroutine(AnimatePanelAndText());

        yield return StartCoroutine(ScaleIn(_currency, _scaleDuration));

        yield return StartCoroutine(ScaleIn(_nextButton, _scaleDuration));
        
        _menuButton.localScale = Vector3.one;
    }

    private IEnumerator AnimatePanelAndText()
    {
        float t = 0f;
        Color startColor = _panel.color;
        float startAlpha = startColor.a;

        while (t < _fadeDuration)
        {
            t += Time.deltaTime;
            float normalized = Mathf.Clamp01(t / _fadeDuration);

            float newAlpha = Mathf.Lerp(startAlpha, _targetBlurAlpha, normalized);
            SetAlpha(_panel, newAlpha);

            float ease = 1 - Mathf.Pow(1 - normalized, 2);
            _winText.localScale = Vector3.one * ease;
            _levelPassedText.localScale = Vector3.one * ease;

            yield return null;
        }

        SetAlpha(_panel, 1f);
        _winText.localScale = Vector3.one;
        _levelPassedText.localScale = Vector3.one;
    }

    private IEnumerator ScaleIn(RectTransform target, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float normalized = Mathf.Clamp01(t / duration);
            float ease = 1 - Mathf.Pow(1 - normalized, 2);
            target.localScale = Vector3.one * ease;
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    private void SetAlpha(Image img, float alpha)
    {
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }
}
