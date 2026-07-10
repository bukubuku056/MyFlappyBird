using UnityEngine;

public class BirdController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float flapForce = 6f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;//让小鸟刚开始游戏时保持在空中
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (rb.gravityScale == 0)
            {
                rb.gravityScale = 2;
            }
            rb.velocity = new Vector2(0, flapForce);
        }

        // 屏幕边界检测：飞出屏幕上下
        Vector3 pos = transform.position;
        Vector3 maxBounds = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));
        Vector3 minBounds = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        if (pos.y > maxBounds.y || pos.y < minBounds.y)
        {
            GameManager.Instance.GameOver();
        }
    }

    // 穿过管道缝隙 → 加分
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("ScoreZone"))
        {
            GameManager.Instance.AddScore();
        }
    }

    // 撞到管道
    void OnCollisionEnter2D(Collision2D other)
    {
        GameManager.Instance.GameOver();
    }
}
