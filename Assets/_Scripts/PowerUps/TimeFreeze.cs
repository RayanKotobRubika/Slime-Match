using System;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class TimeFreeze : PowerUp
{
    [SerializeField] private TimeManager _timeManager;
    [SerializeField] private float _freezeDuration;
    private float _freezeTimer = 0f;
    
    private void Start()
    {
        UpdateChargesText();
    }
    
    private void Update()
    {
        if (_freezeTimer <= 0) return;
        
        _freezeTimer -= Time.deltaTime;
        
        if (_freezeTimer <= 0) _timeManager.ResumeTimer();
    }

    protected override void UseEffect()
    {
        if (_playerData.TimeFreezes <= 0) return;
        
        _playerData.TimeFreezes--;
        UpdateChargesText();
        _timeManager.StopTimer();
        _freezeTimer = _freezeDuration;
    }

    protected override void UpdateChargesText()
    {
        _chargesText.text = _playerData.TimeFreezes.ToString();
    }
}
