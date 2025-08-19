using System;
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;
    [field:SerializeField] public float LevelTime { get; private set; }
    public float LevelTimer { get; private set; }

    [SerializeField] private Slider _timeBar;

    private bool _stopTimer = false;
    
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
    
    private void Start()
    {
        StartTimer();
    }

    private void Update()
    {
        if (_stopTimer) return;
        
        if (LevelTimer <= 0) return;
        
        LevelTimer -= Time.deltaTime;
        _timeBar.value = LevelTimer / LevelTime;

        if (LevelTimer <= 0)
        {
            GameManager.Instance.LoseGame();
        }
    }

    public void StartTimer()
    {
        LevelTimer = LevelTime;
        _timeBar.value = 1;
    }

    public void StopTimer()
    {
        _stopTimer = true;
    }

    public void ReseumeTimer()
    {
        _stopTimer = false;
    }
}
