using UnityEngine;
using UnityEngine.InputSystem;

public class FanPlayer : MonoBehaviour
{
    public bool up;
    public bool down;
    public bool left;
    public bool right;

    public Animator animator;

    void Start()
    {
        PlayerInput playerInput = GetComponent<PlayerInput>();
        playerInput.SwitchCurrentControlScheme("Keyboard&Mouse2", Keyboard.current, Mouse.current);
    }

    void Update()
    {

    }

    public void OnUp(InputValue other)
    {
        up = other.Get<float>() > 0.5f;

        if (up)
        {
            animator.SetTrigger("Fan");
        }
    }

    public void OnDown(InputValue other)
    {
        down = other.Get<float>() > 0.5f;

        if (down)
        {
            animator.SetTrigger("Fan");
        }
    }

    public void OnLeft(InputValue other)
    {
        left = other.Get<float>() > 0.5f;

        if (left)
        {
            animator.SetTrigger("Fan");
        }
    }

    public void OnRight(InputValue other)
    {
        right = other.Get<float>() > 0.5f;

        if (right)
        {
            animator.SetTrigger("Fan");
        }
    }
}
