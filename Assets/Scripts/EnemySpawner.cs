using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public int totalEnemies = 4;
    public ARRaycastManager raycastManager;
    public Button spawnButton;

    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private Pose spawnPose;
    private bool spawnPoseIsValid = false;
    private bool buttonShown = false;

    void Start()
    {
        if (spawnButton != null)
            spawnButton.gameObject.SetActive(false);
    }

    void Update()
    {
        // Only check for plane until it's detected
        if (!spawnPoseIsValid)
        {
            List<ARRaycastHit> hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(new Vector2(Screen.width / 2, Screen.height / 2), hits, TrackableType.PlaneWithinPolygon))
            {
                spawnPoseIsValid = true;
                spawnPose = hits[0].pose;

                if (!buttonShown && spawnButton != null)
                {
                    spawnButton.gameObject.SetActive(true);
                    buttonShown = true;
                }
            }
        }
    }


    public void SpawnEnemies()
    {
        if (spawnPoseIsValid && spawnedEnemies.Count == 0)
        {
            float radius = 2.5f; // Increase for more distance from camera
            Vector3 center = spawnPose.position;
            float y = center.y; // Plane height

            // Get camera forward direction
            Vector3 cameraForward = Camera.main.transform.forward;
            cameraForward.y = 0; // Keep enemies on the plane

            for (int i = 0; i < totalEnemies; i++)
            {
                // Spread enemies in a circle, but offset further along camera forward
                float angle = i * Mathf.PI * 2f / totalEnemies;
                Vector3 circleOffset = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
                Vector3 forwardOffset = cameraForward.normalized * radius;
                Vector3 pos = center + circleOffset + forwardOffset;
                pos.y = y; // Ensure enemies are on the plane

                Debug.Log($"Spawning enemy {i} at {pos}");

                GameObject enemy = Instantiate(enemyPrefabs[Random.Range(0, enemyPrefabs.Length)], pos, Quaternion.identity);
                spawnedEnemies.Add(enemy);

                // Initialize enemy roaming area
                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.Init(center, radius);
                }
            }

            if (spawnButton != null)
                spawnButton.gameObject.SetActive(false);
        }
    }
}