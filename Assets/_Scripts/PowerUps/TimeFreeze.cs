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
        UpdateDisplay();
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
        UpdateDisplay();
        _timeManager.FreezeTimer();
        _freezeTimer = _freezeDuration;
    }

    protected override void UpdateDisplay()
    {
        _chargesText.text = _playerData.TimeFreezes.ToString();
        _priceText.text = _powerUpPrice.ToString();
        _priceDisplay.SetActive(_playerData.TimeFreezes <= 0);
    }

    public override void BuyPowerUp()
    {
        if (_playerData.CurrencyAmount < _powerUpPrice) return;
        
        _playerData.CurrencyAmount -= _powerUpPrice;
        _playerData.TimeFreezes++;
        UpdateDisplay();
    }
}
