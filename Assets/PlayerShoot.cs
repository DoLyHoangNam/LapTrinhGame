using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    // Phải có chữ 'public' thì Unity mới hiện ô để kéo thả
    public GameObject bulletPrefab; 
    public Transform firePoint;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }
}