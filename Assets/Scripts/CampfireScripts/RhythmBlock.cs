using Unity.VisualScripting;
using UnityEngine;

public class RhythmBlock : MonoBehaviour
{

    [Header("지나가는 속도")]
    public float speed = 1f;

    private Rigidbody2D rb;
    private float time;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        time = FindAnyObjectByType<CampfireTimer>().time;
    }

    void Start()
    {
        if (time > 120)
        {
            rb.linearVelocity = new Vector2(0, -(speed * 2));
        }
        else
        {
            rb.linearVelocity = new Vector2(0, -speed);
        }
    }

    void Update()
    {
        if(rb.position.y < -1)
        {
            Destroy(gameObject);
        }
    }
}
