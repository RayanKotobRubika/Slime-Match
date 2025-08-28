using System;
using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private PlayerData _playerData;
    private int _currencies;

    private void Awake()
    {
        _currencies = _playerData.CurrencyAmount;
        _text.text = _playerData.CurrencyAmount.ToString();
    }

    private void Update()
    {
        if (_currencies == _playerData.CurrencyAmount) return;
        
        _currencies = _playerData.CurrencyAmount;
        _text.text = _playerData.CurrencyAmount.ToString();
    }
}
