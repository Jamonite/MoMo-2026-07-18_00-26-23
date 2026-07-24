using UnityEngine;
using Zenject;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;
    private const string IS_RUNNING = "IsRunning";
    private const string X_INPUT = "XInput";
    private const string Y_INPUT = "YInput";
    private PlayerInputController playerInputController;
    private Player player;
    
    [Inject]
    public void Construct(PlayerInputController playerInputController, Player player)
    {
        this.playerInputController = playerInputController;
        this.player = player;
    }
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
 
    private void Update()
    {
        animator.SetBool(IS_RUNNING, player.IsRunning());
        Vector2 direction = playerInputController.GetLookDirection(transform.position);
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            animator.SetFloat(X_INPUT, Mathf.Sign(direction.x));
            animator.SetFloat(Y_INPUT, 0f);
        }
        else 
        {
            animator.SetFloat(X_INPUT, 0f);
            animator.SetFloat(Y_INPUT, Mathf.Sign(direction.y));
        }
    }
}