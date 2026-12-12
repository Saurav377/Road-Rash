using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSpawner : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject[] roadPrefabs;   // Array of roads
    public GameObject finishLine;
    public Transform spawnPoint;

    public bool hasSpawned = false;

    public bool isFinishLine;
    PlayerScript player;
    CameraScript cam;
    PositionChecker positionChecker;


    private void Start()
    {
        player = FindAnyObjectByType<PlayerScript>();
        cam = FindAnyObjectByType<CameraScript>();
        positionChecker = FindAnyObjectByType<PositionChecker>();
        positionChecker.NumberOfTracks--;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!hasSpawned)
        {
            if (other.CompareTag("Player"))
            {
                if (!isFinishLine)
                {
                    if (positionChecker.NumberOfTracks == 0)
                    {
                        SpawnFinishLine();
                    }
                    else
                    {
                        SpawnRoad();
                    }
                    hasSpawned = true;
                }
                else
                {
                    StartCoroutine(Win());
                    SpawnRoad();
                    hasSpawned = true;
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
        }
    }

    void SpawnRoad()
    {
        if (roadPrefabs.Length == 0)
        {
            Debug.LogWarning("No road prefabs assigned!");
            return;
        }

        int randomIndex = Random.Range(0, roadPrefabs.Length);
        GameObject selectedRoad = roadPrefabs[randomIndex];

        Instantiate(selectedRoad, spawnPoint.position, spawnPoint.rotation);
    }

    void SpawnFinishLine()
    {
        Instantiate(finishLine, spawnPoint.position, spawnPoint.rotation);
    }

    IEnumerator Win()
    {
        player.Win();
        cam.WinCam();
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Game");
    }
}