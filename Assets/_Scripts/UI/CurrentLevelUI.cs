using System;
using TMPro;
using UnityEngine;

public class CurrentLevelUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    [SerializeField] private PlayerData _playerData;

    private void Awake()
    {
        _text.text = $"LEVEL {_playerData.CurrentLevel.ToString()}";
    }
}
