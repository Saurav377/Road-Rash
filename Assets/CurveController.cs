using System.Collections;
using UnityEngine;

public class CurveController : MonoBehaviour
{
    [Header("Current Values")]
    public float sidewayStrength = -0.001f;
    public float backwardStrength = -0.0002f;

    [Header("Smooth Settings")]
    public float smoothSpeed = 1f;

    private float targetSideway;
    private float targetBackward;
    PlayerScript player;

    public float fadeStart, fadeEnd;

    void Start()
    {
        PickNewTargets();
        StartCoroutine(CurveRoad());
        player = FindAnyObjectByType<PlayerScript>();
        Shader.SetGlobalFloat("_FadeStart", fadeStart);
        Shader.SetGlobalFloat("_FadeEnd", fadeEnd);
    }

    void Update()
    {
        if (player == null) return;

        // Map player speed to smooth speed
        float speedPercent = player.currentSpeed / player.maxSpeed;
        smoothSpeed = speedPercent * 0.2f;

        // Smoothly move toward target values
        sidewayStrength = Mathf.Lerp(sidewayStrength, targetSideway, smoothSpeed * Time.deltaTime);
        backwardStrength = Mathf.Lerp(backwardStrength, targetBackward, smoothSpeed * Time.deltaTime);

        Shader.SetGlobalFloat("_SidewayStrength", sidewayStrength);
        Shader.SetGlobalFloat("_BackwardStrength", backwardStrength);
    }

    IEnumerator CurveRoad()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3f, 5f));
            PickNewTargets();
        }
    }

    void PickNewTargets()
    {
        float maxSideChange = 0.002f;
        float maxBackChange = 0.0008f;

        targetSideway = sidewayStrength + Random.Range(-0.005f, 0.005f);
        targetBackward = backwardStrength + Random.Range(-0.0005f, 0.001f);

        // clamp to safe limits
        targetSideway = Mathf.Clamp(targetSideway, -0.005f, 0.005f);
        targetBackward = Mathf.Clamp(targetBackward, -0.002f, 0.002f);
    }

    void OnApplicationQuit()
    {
        ResetCurve();
    }

    void ResetCurve()
    {
        Shader.SetGlobalFloat("_SidewayStrength", 0f);
        Shader.SetGlobalFloat("_BackwardStrength", 0f);
    }
}