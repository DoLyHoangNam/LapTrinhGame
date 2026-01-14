using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Hàm này tự chạy khi có vật thể khác (đạn) chạm vào
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem thứ chạm vào có phải là đạn không
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject); // Xóa viên đạn
            Destroy(gameObject);       // Xóa chính kẻ địch
        }
    }
}