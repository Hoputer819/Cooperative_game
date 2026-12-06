using UnityEngine;
using UnityEngine.InputSystem;

public class HunterPlayer : MonoBehaviour
{
    private bool animalInRange;
    public Direction[] directions;
    private int currentDirection;
    private SpriteRenderer sr;

    public Sprite hunter1;
    public Sprite hunter2;
    public Sprite hunter3;
    public Sprite hunter4;
    public Sprite hunter5;
    public Sprite hunter6;
    public Sprite hunter7;
    public Sprite hunter8;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void OnMove1()
    {
        transform.position = new Vector2(-0.15f, 3.5f);
        currentDirection = 0;
        sr.sprite = hunter1;
    }

    public void OnMove2()
    {
        transform.position = new Vector2(3.8f, 2.6f);
        currentDirection = 1;
        sr.sprite = hunter2;
    }

    public void OnMove3()
    {
        transform.position = new Vector2(5.1f, 0.7f);
        currentDirection = 2;
        sr.sprite = hunter3;
    }

    public void OnMove4()
    {
        transform.position = new Vector2(4f, -0.9f);
        currentDirection = 3;
        sr.sprite = hunter4;
    }

    public void OnMove5()
    {
        transform.position = new Vector2(-0.15f, -2f);
        currentDirection = 4;
        sr.sprite = hunter5;
    }

    public void OnMove6()
    {
        transform.position = new Vector2(-4.05f, -1f);
        currentDirection = 5;
        sr.sprite = hunter6;
    }

    public void OnMove7()
    {
        transform.position = new Vector2(-5.4f, 0.7f);
        currentDirection = 6;
        sr.sprite = hunter7;
    }

    public void OnMove8()
    {
        transform.position = new Vector2(-3.9f, 2.5f);
        currentDirection = 7;
        sr.sprite = hunter8;
    }

    public void OnAttack()
    {
        if (directions[currentDirection].animalOrder.Count > 0)
        {
            Destroy(directions[currentDirection].animalOrder.Dequeue());
        }
    }
}
