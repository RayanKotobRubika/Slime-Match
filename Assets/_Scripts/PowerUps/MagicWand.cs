using System;
using UnityEngine;

public class MagicWand : PowerUp
{
    [SerializeField] private MatchManager _matchManager;

    private void Start()
    {
        UpdateDisplay();
    }

    protected override void UseEffect()
    {
        if (_playerData.MagicWands <= 0) return;
        
        _playerData.MagicWands--;
        UpdateDisplay();
        _matchManager.MatchFirstFoundPair();
    }

    protected override void UpdateDisplay()
    {
        _chargesText.text = _playerData.MagicWands.ToString();
        _priceText.text = _powerUpPrice.ToString();
        _priceDisplay.SetActive(_playerData.MagicWands <= 0);
    }

    public override void BuyPowerUp()
    {
        if (_playerData.CurrencyAmount < _powerUpPrice) return;
        
        _playerData.CurrencyAmount -= _powerUpPrice;
        _playerData.MagicWands++;
        UpdateDisplay();
    }
}
