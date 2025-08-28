using UnityEngine;
using UnityEngine.UI;

public class BouncyButton : MonoBehaviour
{
    private Button _button;
    
    [SerializeField] private float _bScaleFactor = 1.1f;
    [SerializeField] private float _bDuration = 0.15f;
    private Vector3 _originalScale;
    private Coroutine _scaleCoroutine;
    
    private void Awake()
    {
        _originalScale = transform.localScale;
        
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(OnButtonClick);
        }
    }

    private void OnButtonClick()
    {
        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            transform.localScale = _originalScale;
        }
        _scaleCoroutine = StartCoroutine(CoroutineUtils.BouncyScale(transform, _bScaleFactor, _bDuration, true));
    }
}
