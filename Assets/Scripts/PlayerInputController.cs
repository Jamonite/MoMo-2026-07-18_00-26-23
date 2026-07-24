using UnityEngine;

public class PlayerInputController
{
    private readonly InputService inputService;

    public PlayerInputController(InputService inputService)
    {
        this.inputService = inputService;
    }
    public Vector2 GetMovementDirection()
    {
        return inputService.GetMovementVector().normalized;
    }

    public Vector2 GetLookDirection(Vector3 playerPosition)
    {
        Vector3 mouseScreenPosition = inputService.GetMouseScreenPosition();

        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;
        return (mouseWorldPosition - playerPosition).normalized;
    }
}
