using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 1.0f;
    private float roamRadius = 1.5f;
    private Vector3 planeCenter;
    private Vector3 targetPosition;
    private float planeY;
    private bool initialized = false;

    // Call this from EnemySpawner after instantiating
    public void Init(Vector3 center, float radius)
    {
        planeCenter = center;
        roamRadius = radius;
        planeY = center.y;
        initialized = true;
        SetRandomTarget();
    }

    void Start()
    {
        // If not initialized by spawner, default to spawn position
        if (!initialized)
        {
            planeCenter = transform.position;
            roamRadius = 1.5f;
            planeY = transform.position.y;
            SetRandomTarget();
        }
    }

    void Update()
    {
        if (targetPosition != Vector3.zero)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // If reached target, pick a new one
            if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
            {
                SetRandomTarget();
            }
        }
    }

    void SetRandomTarget()
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float distance = Random.Range(roamRadius * 0.5f, roamRadius);
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * distance;
        targetPosition = planeCenter + offset;
        targetPosition.y = planeY;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(gameObject); // enemy destroyed
            Destroy(collision.gameObject); // bullet destroyed

            // 👉 Update UI
            UIManager.instance.ReduceEnemies();
        }
    }
}