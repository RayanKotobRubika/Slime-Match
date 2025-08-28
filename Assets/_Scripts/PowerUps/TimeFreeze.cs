using System;
using UnityEngine;

public class TimeFreeze : PowerUp
{
    [SerializeField] private TimeManager _timeManager;
    [SerializeField] private float _freezeDuration;
    private float _freezeTimer = 0f;
    
    private void Update()
    {
        if (_freezeTimer <= 0) return;
        
        _freezeTimer -= Time.deltaTime;
        
        if (_freezeTimer <= 0) _timeManager.ResumeTimer();
    }

    protected override void UseEffect()
    {
        _timeManager.StopTimer();
        _freezeTimer = _freezeDuration;
    }
}
