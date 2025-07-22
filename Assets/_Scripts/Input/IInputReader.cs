using UnityEngine;

public interface IInputReader
{
    Vector2 CurrentFingerPosition { get; }
    void EnablePlayerActions();
}