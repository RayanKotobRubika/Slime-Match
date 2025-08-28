using UnityEngine;
using UnityEngine.UI;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private ParticleSystem _selectionVFX;
    [SerializeField] private Vector3 _particleOffset;
    protected Button _button;
    
    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(PlayVFX);
        }
    }
    
    private void PlayVFX()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(transform.position);
        Quaternion rotation = Quaternion.LookRotation(Camera.main.transform.forward, Vector3.up);
        ParticleSystem ps = Instantiate(_selectionVFX, worldPos + _particleOffset, rotation);
        ps.transform.position += Vector3.forward * 10f;
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax);
    }
}
