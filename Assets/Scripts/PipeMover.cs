using UnityEngine;

public class PipeMover : MonoBehaviour
{
    public float speed = 2f;  

    void Update()
    {
        // 每帧向左移动
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // 超出屏幕左边就销毁
        if (transform.position.x < -10f)
        {
            Destroy(gameObject);
        }
    }
}
