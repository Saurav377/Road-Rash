using UnityEngine;

public class vehicleSpawner : MonoBehaviour
{
    [Header("Player Follow")]
    public Transform player;
    private Vector3 offset;

    [Header("Spawning")]
    public Transform[] spawnPoints;
    public GameObject[] vehicles;
    public float spawnInterval = 3f;
    PlayerScript playerScript;

    private float timer;

    void Start()
    {
        if (player != null)
        {
            offset = transform.position - player.position;
        }
        playerScript = FindAnyObjectByType<PlayerScript>();
    }

    void Update()
    {
        FollowPlayer();
        HandleSpawning();
        float speedPercent = playerScript.currentSpeed / playerScript.maxSpeed;
        spawnInterval = Mathf.Lerp(3f, 0.5f, speedPercent);
    }

    void FollowPlayer()
    {
        if (player == null) return;

        Vector3 pos = transform.position;
        pos.z = player.position.z + offset.z;

        transform.position = pos;
    }

    void HandleSpawning()
    {
        if (spawnPoints.Length == 0 || vehicles.Length == 0) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnVehicle();
            timer = 0f;
        }
    }
    void SpawnVehicle()
    {
        int index = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[index];
        GameObject vehicle = vehicles[Random.Range(0, vehicles.Length)];

        Vector3 spawnPos = spawnPoint.position;

        float offset = 0f;

        // Different offset ranges depending on spawn point
        if (index == 0)
            offset = Random.Range(0f, 2f);
        else if (index == 5)
            offset = Random.Range(-2f, 0f);
        else
            offset = Random.Range(-2f, 2f); // default for others

        spawnPos.x += offset;

        GameObject obstacle = Instantiate(vehicle, spawnPos, spawnPoint.rotation);

        if (spawnPoint == spawnPoints[0] || spawnPoint == spawnPoints[1] || spawnPoint == spawnPoints[2])
        {
            obstacle.GetComponent<vehicleScript>().forward = true;
        }
    }

}