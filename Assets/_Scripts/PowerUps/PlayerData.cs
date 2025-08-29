using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerPowerUps", menuName = "VACSummerProject/Player/PlayerPowerUps")]
public class PlayerData : ScriptableObject
{
    [Header("Level")]
    [SerializeField] public int CurrentLevel = 1;
    [SerializeField] public List<GameGridData> Levels;
    
    [Header("Currency")]
    [SerializeField] public int CurrencyAmount;
    
    [Header("Hearts")]
    [SerializeField] public int MaxHearts;
    [SerializeField] public int CurrentHearts;
    [SerializeField] public float HeartRecoveryTime;
    
    [Header("PowerUps")]
    [SerializeField] public int MagicWands;
    [SerializeField] public int Shuffles;
    [SerializeField] public int TimeFreezes;
}
