using UnityEngine;

public class RewardManager : MonoBehaviour
{
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private int _currenciesPerWin;
    [SerializeField] private int _currenciesPerLoss;

    public void EndGameReward(bool isWin)
    {
        _playerData.CurrencyAmount += isWin ? _currenciesPerWin : _currenciesPerLoss;
    }
}
