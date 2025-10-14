using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialTextScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private Image _crabImage;
    [SerializeField] private Image _textBox;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TutorialGrid _tutorialGrid;
    [SerializeField] private InputReader _inputReader;
    private Button _skipButton;

    [Header("Animation Parameters")]
    [SerializeField] private float _canvasGroupFadeInDuration = 1f;
    [SerializeField] private float _crabUpTime = 1f;
    [SerializeField] private float _crabInitialY = -300f;
    [SerializeField] private float _crabTargetY = 150f;
    [SerializeField] private float _bubbleScaleTime = 0.5f;
    [SerializeField] private float _textScaleDelay = 0.2f;
    [SerializeField] private float _textScaleTime = 0.5f;

    private void Awake()
    {
        ResetScreen();
        _skipButton = GetComponent<Button>();
    }

    public void AddListenerToScreen()
    {
        _skipButton.onClick.AddListener(() => _tutorialGrid.ContinueSequence());
    }

    public void RemoveListenerToScreen()
    {
        _skipButton.onClick.RemoveAllListeners();
    }

    public void DisplayScreen(TutorialSequenceElement sequenceElement)
    {
        ResetScreen();
        AddListenerToScreen();
        _inputReader.DisablePlayerActions();
        _text.text = sequenceElement.Text;
        StartCoroutine(DisplayScreenCoroutine());
    }

    public void UpdateScreen(TutorialSequenceElement sequenceElement)
    {
        StartCoroutine(UpdateScreenCoroutine(sequenceElement));
    }
    
    public void HideScreen()
    {
        RemoveListenerToScreen();
        _inputReader.EnablePlayerActions();
        StartCoroutine(HideScreenCoroutine());
    }

    private void ResetScreen()
    {
        _canvasGroup.alpha = 0;
        Vector2 crabPos = _crabImage.rectTransform.anchoredPosition;
        crabPos.y = _crabInitialY;
        _crabImage.rectTransform.anchoredPosition = crabPos;
        _textBox.rectTransform.localScale = Vector3.zero;
        _text.rectTransform.localScale = Vector3.zero;
    }

    private IEnumerator HideScreenCoroutine()
    {
        float timer = 0f;

        Vector2 crabStart = _crabImage.rectTransform.anchoredPosition;
        Vector2 crabTarget = crabStart;
        crabTarget.y = _crabInitialY;

        Vector3 bubbleStart = _textBox.rectTransform.localScale;
        Vector3 textStart = _text.rectTransform.localScale;

        while (timer < Mathf.Max(_canvasGroupFadeInDuration, _crabUpTime, _bubbleScaleTime, _textScaleTime))
        {
            float tCanvas = Mathf.Clamp01(timer / _canvasGroupFadeInDuration);
            _canvasGroup.alpha = Mathf.Lerp(1, 0, tCanvas);

            float tCrab = Mathf.Clamp01(timer / _crabUpTime);
            _crabImage.rectTransform.anchoredPosition = Vector2.Lerp(crabStart, crabTarget, tCrab);

            float tBubble = Mathf.Clamp01(timer / _bubbleScaleTime);
            _textBox.rectTransform.localScale = Vector3.Lerp(bubbleStart, Vector3.zero, tBubble);

            float tText = Mathf.Clamp01(timer / _textScaleTime);
            _text.rectTransform.localScale = Vector3.Lerp(textStart, Vector3.zero, tText);

            timer += Time.deltaTime;
            yield return null;
        }

        _canvasGroup.alpha = 0;
        _crabImage.rectTransform.anchoredPosition = crabTarget;
        _textBox.rectTransform.localScale = Vector3.zero;
        _text.rectTransform.localScale = Vector3.zero;
    }

    private IEnumerator DisplayScreenCoroutine()
    {
        float timer = 0f;
        Vector2 crabStart = _crabImage.rectTransform.anchoredPosition;
        crabStart.y = _crabInitialY;
        Vector2 crabTarget = crabStart;
        crabTarget.y = _crabTargetY;
        Vector3 bubbleStart = Vector3.zero;
        Vector3 bubbleTarget = Vector3.one;
        Vector3 textStart = Vector3.zero;
        Vector3 textTarget = Vector3.one;
        _text.rectTransform.localScale = Vector3.zero;

        while (timer < Mathf.Max(_canvasGroupFadeInDuration, _crabUpTime, _bubbleScaleTime))
        {
            float tCanvas = Mathf.Clamp01(timer / _canvasGroupFadeInDuration);
            _canvasGroup.alpha = Mathf.Lerp(0, 1, tCanvas);
            float tCrab = Mathf.Clamp01(timer / _crabUpTime);
            _crabImage.rectTransform.anchoredPosition = Vector2.Lerp(crabStart, crabTarget, tCrab);
            timer += Time.deltaTime;
            yield return null;
        }

        _canvasGroup.alpha = 1;
        _crabImage.rectTransform.anchoredPosition = crabTarget;

        if (_textScaleDelay > 0)
            yield return new WaitForSeconds(_textScaleDelay);

        timer = 0f;
        while (timer < _textScaleTime)
        {
            float tText = Mathf.Clamp01(timer / _textScaleTime);
            _textBox.rectTransform.localScale = Vector3.Lerp(Vector3.zero, bubbleTarget, tText);
            _text.rectTransform.localScale = Vector3.Lerp(Vector3.zero, textTarget, tText);
            timer += Time.deltaTime;
            yield return null;
        }

        _textBox.rectTransform.localScale = bubbleTarget;
        _text.rectTransform.localScale = textTarget;
    }

    private IEnumerator UpdateScreenCoroutine(TutorialSequenceElement sequenceElement)
    {
        float timer = 0f;
        Vector3 bubbleStart = _textBox.rectTransform.localScale;
        Vector3 textStart = _text.rectTransform.localScale;

        while (timer < Mathf.Max(_bubbleScaleTime, _textScaleTime))
        {
            float tBubble = Mathf.Clamp01(timer / _bubbleScaleTime);
            _textBox.rectTransform.localScale = Vector3.Lerp(bubbleStart, Vector3.zero, tBubble);
            float tText = Mathf.Clamp01(timer / _textScaleTime);
            _text.rectTransform.localScale = Vector3.Lerp(textStart, Vector3.zero, tText);
            timer += Time.deltaTime;
            yield return null;
        }

        _textBox.rectTransform.localScale = Vector3.zero;
        _text.rectTransform.localScale = Vector3.zero;
        
        _text.text = sequenceElement.Text;

        if (_textScaleDelay > 0)
            yield return new WaitForSeconds(_textScaleDelay);

        timer = 0f;
        Vector3 bubbleTarget = Vector3.one;
        Vector3 textTarget = Vector3.one;
        while (timer < _bubbleScaleTime)
        {
            float tBubble = Mathf.Clamp01(timer / _bubbleScaleTime);
            _textBox.rectTransform.localScale = Vector3.Lerp(Vector3.zero, bubbleTarget, tBubble);
            float tText = Mathf.Clamp01(timer / _textScaleTime);
            _text.rectTransform.localScale = Vector3.Lerp(Vector3.zero, textTarget, tText);
            timer += Time.deltaTime;
            yield return null;
        }

        _textBox.rectTransform.localScale = bubbleTarget;
        _text.rectTransform.localScale = textTarget;
    }
}
