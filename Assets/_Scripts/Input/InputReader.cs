using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

[CreateAssetMenu(fileName = "InputReader", menuName = "VACSummerProject/Input/InputReader")]
public class InputReader : ScriptableObject
{
    public event UnityAction<Vector2> OnTouchBegan = delegate { };
    public event UnityAction<Vector2> OnTouchEnded = delegate { };

    public void EnablePlayerActions()
    {
        if (!EnhancedTouchSupport.enabled)
            EnhancedTouchSupport.Enable();

        Touch.onFingerDown += HandleFingerDown;
        Touch.onFingerUp += HandleFingerUp;
    }

    public void DisablePlayerActions()
    {
        Touch.onFingerDown -= HandleFingerDown;
        Touch.onFingerUp -= HandleFingerUp;

        if (EnhancedTouchSupport.enabled)
            EnhancedTouchSupport.Disable();
    }

    private void HandleFingerDown(Finger finger)
    {
        OnTouchBegan.Invoke(finger.currentTouch.screenPosition);
    }

    private void HandleFingerUp(Finger finger)
    {
        OnTouchEnded.Invoke(finger.currentTouch.screenPosition);
    }
}