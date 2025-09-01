using UnityEngine;

public class Shuffle : PowerUp
{
    [SerializeField] private GameGrid _gameGrid;
    [SerializeField] private MatchData _matchData;
    
    private void Start()
    {
        UpdateDisplay();
    }
    
    protected override void UseEffect()
    {
        if (_playerData.Shuffles <= 0) return;
        
        _playerData.Shuffles--;
        UpdateDisplay();
        _gameGrid.ShuffleGrid();
    }

    protected override void UpdateDisplay()
    {
        _chargesText.text = _playerData.Shuffles.ToString();
        _priceText.text = _powerUpPrice.ToString();
        _priceDisplay.SetActive(_playerData.Shuffles <= 0);
    }

    public override void BuyPowerUp()
    {
        if (_playerData.CurrencyAmount < _powerUpPrice) return;
        
        _playerData.CurrencyAmount -= _powerUpPrice;
        _playerData.Shuffles++;
        UpdateDisplay();
    }
}
