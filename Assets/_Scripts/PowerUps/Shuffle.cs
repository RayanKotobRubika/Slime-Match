using UnityEngine;

public class Shuffle : PowerUp
{
    [SerializeField] private GameGrid _gameGrid;
    
    protected override void UseEffect()
    {
        _gameGrid.ShuffleGrid();
    }
}
