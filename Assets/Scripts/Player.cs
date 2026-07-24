using UnityEngine;
using Zenject;

public class Player : MonoBehaviour
{
    [SerializeField] private float movingSpeed = 5f;
    private Rigidbody2D rb;
    private PlayerInputController playerInputController;
    private float minMovingSpeed = 0.01f;
    private bool isRunning = false;
    [Inject]
    public void Construct(PlayerInputController playerInputController)
    {
        this.playerInputController = playerInputController;
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
 
    private void FixedUpdate()
    {
        HandleMovement();
    }
    private void HandleMovement()
    {
        Vector2 inputVector = playerInputController.GetMovementDirection();
        rb.MovePosition(rb.position + inputVector * (movingSpeed * Time.fixedDeltaTime));

        if (Mathf.Abs(inputVector.x) > minMovingSpeed || Mathf.Abs(inputVector.y) > minMovingSpeed)
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }
    public bool IsRunning()
    {
        return isRunning;
    }


}