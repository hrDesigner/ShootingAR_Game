using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform arCamera;
    public float shootForce = 500f;
    public int maxShots = 5;
    private int currentShots = 0;

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began && currentShots < maxShots)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.Log("Shoot called"); // For troubleshooting
        currentShots++;

        // Calculate the center of the screen
        Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
        Ray ray = Camera.main.ScreenPointToRay(screenCenter);

        // Instantiate bullet at camera position, facing forward
        GameObject bullet = Instantiate(bulletPrefab, arCamera.position, Quaternion.LookRotation(ray.direction));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(ray.direction * shootForce);
        Destroy(bullet, 3f);

        // 👉 Update UI
        UIManager.instance.ReduceShots();
    }
}