using System;
using UnityEngine;

public class MagicWand : PowerUp
{
    [SerializeField] private MatchManager _matchManager;

    private void Start()
    {
        UpdateChargesText();
    }

    protected override void UseEffect()
    {
        if (_playerData.MagicWands <= 0) return;
        
        _playerData.MagicWands--;
        UpdateChargesText();
        _matchManager.MatchFirstFoundPair();
    }

    protected override void UpdateChargesText()
    {
        _chargesText.text = _playerData.MagicWands.ToString();
    }
}
