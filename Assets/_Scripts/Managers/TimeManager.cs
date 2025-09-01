using System;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;
    [SerializeField] private PlayerData _playerData;
    public float LevelTime { get; private set; }
    public float LevelTimer { get; private set; }

    [SerializeField] private Image _timeBar;
    [SerializeField] private Color _freezeColor;
    private Color _regularColor;
    
    [SerializeField] private float _bonusTimeOnMatch;

    private bool _stopTimer = false;
    
    private void Awake()
    {
        InitializeSingleton();
        _regularColor = _timeBar.color;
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
    
    private void Start()
    {
        StartTimer();
    }

    private void Update()
    {
        if (_stopTimer) return;
        
        if (LevelTimer <= 0) return;
        
        LevelTimer -= Time.deltaTime;
        _timeBar.fillAmount = LevelTimer / LevelTime;

        if (LevelTimer <= 0)
        {
            GameManager.Instance.LoseGame();
        }
    }

    private void StartTimer()
    {
        LevelTime = _playerData.Levels[_playerData.CurrentLevel].Timer;
        LevelTimer = LevelTime;
        _timeBar.fillAmount = 1;
    }

    public void FreezeTimer()
    {
        _stopTimer = true;
        _timeBar.color = _freezeColor;
    }
    
    public void PauseTimer()
    {
        _stopTimer = true;
    }

    public void ResumeTimer()
    {
        _stopTimer = false;
        _timeBar.color = _regularColor;
    }

    public void AddBonusTime()
    {
        LevelTimer += _bonusTimeOnMatch;
        if (LevelTimer >= LevelTime)
        {
            LevelTimer = LevelTime;
        }
    }
    
}
