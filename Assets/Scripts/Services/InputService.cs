using UnityEngine;
using UnityEngine.InputSystem;

public class InputService
{
    private PlayerInputActions playerInputActions;
    public InputService()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Enable();
    }
    public Vector2 GetMovementVector()
    {
        return playerInputActions.Player.Move.ReadValue<Vector2>();
    }
    public Vector3 GetMouseScreenPosition()
    {
        return Mouse.current.position.ReadValue();
    }
}
