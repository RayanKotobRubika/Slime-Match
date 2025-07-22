using System;
using System.ComponentModel;
using TMPro;
using UnityEngine;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
  
    [SerializeField] private Color _badColor = Color.red;
    [SerializeField] private Color _neutralColor = Color.yellow;
    [SerializeField] private Color _goodColor = Color.cyan;

    [SerializeField] private float _badValue     = 50;
    [SerializeField] private float _neutralValue = 60;
  
    [Header("Debug")]
    [SerializeField] private float _fps;
  
    private const float UpdateInterval = .1f;
    
    private float _accum;
    private float _frames;
    private float _timeLeft;
    
    [SerializeField] private InputReader _input;

    private void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = (int)Screen.currentResolution.refreshRateRatio.value;
    }

    private void Update()
    {
        _timeLeft -= Time.deltaTime;
        _accum    += Time.timeScale / Time.deltaTime;
        ++_frames;

        if (!(_timeLeft <= 0)) return;
        
        _fps = _accum / _frames;
              
        if (_fps < _badValue)
        {
            text.color = _badColor;
        }
        else if(_fps < _neutralValue )
        {
            text.color = _neutralColor;
        }
        else
        {
            text.color = _goodColor;
        }

        float displayFps =  Mathf.Clamp(_fps, 0, 60);
        text.text = displayFps.ToString("f1");
        _timeLeft  = UpdateInterval;
        _accum     = 0;
        _frames    = 0;
    }
}