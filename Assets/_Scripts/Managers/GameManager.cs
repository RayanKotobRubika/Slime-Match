using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool GameStarted { get; private set; } = false;
    public bool GameEnded { get; private set; } = false;
    public bool IsWin { get; private set; } = false;
    
    [SerializeField] private InputReader _input;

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
        
        TimeManager.Instance.StopTimer();
        
        Debug.Log("You Win");
    }

    public void LoseGame()
    {
        _input.DisablePlayerActions();
        
        Debug.Log("Game Over");
    }
}
