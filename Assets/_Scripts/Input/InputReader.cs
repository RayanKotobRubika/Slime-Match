using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;
using static TouchInputActions;

[CreateAssetMenu(fileName = "InputReader", menuName = "VACSummerProject/Input/InputReader")]
public class InputReader : ScriptableObject, ITouchActions, IInputReader
{
    public event UnityAction<bool> Touch = delegate { };
    
    public TouchInputActions InputActions;
    
    public Vector2 CurrentFingerPosition => InputActions.Touch.TouchPosition.ReadValue<Vector2>();
    public bool IsTouching => InputActions.Touch.TouchPress.IsPressed();
    
    public void EnablePlayerActions()
    {
        if (InputActions == null)
        {
            InputActions = new TouchInputActions();
            InputActions.Touch.SetCallbacks(this);
        }
        InputActions.Enable();
    }

    public void DisablePlayerActions()
    {
        InputActions?.Disable();
    }
    
    public void OnTouchPress(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
                Touch.Invoke(true);
                break;
            case InputActionPhase.Canceled:
                Touch.Invoke(false);
                break;
        }
    }

    public void OnTouchPosition(InputAction.CallbackContext context)
    {}
}