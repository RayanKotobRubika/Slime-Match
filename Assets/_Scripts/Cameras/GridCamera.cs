using UnityEngine;

public class GridCamera : MonoBehaviour
{
    public static GridCamera Instance { get; private set; }
    
    public Camera Cam;

    private void Awake()
    {
        InitializeSingleton();
        Cam = GetComponent<Camera>();
    }

    private void InitializeSingleton()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(gameObject); 
        } 
        else 
        { 
            Instance = this; 
        }
    }
}
