using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f; // Tốc độ bay

    void Update()
    {
        // Giúp viên đạn bay thẳng lên phía trước
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Tự biến mất khi chạm vào bất cứ thứ gì
        Destroy(gameObject);
    }
}