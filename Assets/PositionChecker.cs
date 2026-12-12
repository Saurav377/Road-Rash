using UnityEngine;
using TMPro;

public class PositionChecker : MonoBehaviour
{
    [Header("Setup")]
    public Transform player;
    public Transform[] racers;

    [Header("UI")]
    public TMP_Text positionText;

    public int NumberOfTracks = 3;

    void Update()
    {
        UpdatePosition();
    }

    void UpdatePosition()
    {
        if (player == null || racers.Length == 0) return;

        int rank = 1;

        foreach (Transform racer in racers)
        {
            if (racer == null) continue;

            if (racer != player && racer.position.z > player.position.z)
            {
                rank++;
            }
        }

        int total = racers.Length;

        positionText.text = rank + "/" + (total+1);
    }
}