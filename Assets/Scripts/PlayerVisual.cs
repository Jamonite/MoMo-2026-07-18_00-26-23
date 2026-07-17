using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;
    private const string IS_RUNNING = "IsRunning";
    private const string X_INPUT = "XInput";
    private const string Y_INPUT = "YInput";
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        animator.SetBool(IS_RUNNING, Player.Instance.IsRunning());
        Vector3 mouseScreenPosition = GameInput.Instance.GetMousePosition();
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);
        mouseWorldPosition.z = 0f;
        Vector2 direction = (mouseWorldPosition - transform.position).normalized;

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