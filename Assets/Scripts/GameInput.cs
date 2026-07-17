using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }
    private PlayerInputActions playerinputactions;
    private void Awake()
    {
        Instance = this;
        playerinputactions = new PlayerInputActions();
        playerinputactions.Enable();
    }
    public Vector2 GetMovementVector()
    {
        Vector2 inputVector = playerinputactions.Player.Move.ReadValue<Vector2>();
        return inputVector;
    }

    public Vector3 GetMousePosition()
    {
        
        return Mouse.current.position.ReadValue();
    }
}
