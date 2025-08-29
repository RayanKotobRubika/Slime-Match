using UnityEngine;

public class Shuffle : PowerUp
{
    [SerializeField] private GameGrid _gameGrid;
    
    private void Start()
    {
        UpdateChargesText();
    }
    
    protected override void UseEffect()
    {
        if (_playerData.Shuffles <= 0) return;
        
        _playerData.Shuffles--;
        UpdateChargesText();
        _gameGrid.ShuffleGrid();
    }

    protected override void UpdateChargesText()
    {
        _chargesText.text = _playerData.Shuffles.ToString();
    }
}
