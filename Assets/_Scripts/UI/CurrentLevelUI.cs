using System;
using TMPro;
using UnityEngine;

public class CurrentLevelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private int _levelOffset = 0;

    private void Awake()
    {
        _text.text = $"LEVEL {(_playerData.CurrentLevel + _levelOffset).ToString()}";
    }
}
