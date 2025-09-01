using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool GameStarted { get; private set; } = false;
    public bool GameEnded { get; private set; } = false;
    public bool IsWin { get; private set; } = false;
    
    [SerializeField] private InputReader _input;
    [SerializeField] private PlayerData _playerData;
    [SerializeField] private RewardManager _rewardManager;
    [SerializeField] private TimeManager _timeManager;
    [SerializeField] private GameObject _pauseScreen;
    [SerializeField] private GameObject _winScreen;
    [SerializeField] private GameObject _loseScreen;

    private void Awake()
    {
        InitializeSingleton();
    }

    private void InitializeSingleton()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        }
    }

    public void WinGame()
    {
        _input.DisablePlayerActions();
        
        TimeManager.Instance.PauseTimer();
        
        _rewardManager.EndGameReward(true);
        _winScreen.SetActive(true);

        if (_playerData.CurrentLevel + 1 < _playerData.Levels.Count) _playerData.CurrentLevel++;
    }

    public void LoseGame()
    {
        _input.DisablePlayerActions();
        
        _rewardManager.EndGameReward(false);
        _loseScreen.SetActive(true);
    }

    public void PauseGame()
    {
        _timeManager.PauseTimer();
        _pauseScreen.SetActive(true);
    }

    public void UnpauseGame()
    {
        _pauseScreen.SetActive(false);
        _timeManager.ResumeTimer();
    }
}
