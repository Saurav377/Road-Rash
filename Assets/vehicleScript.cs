using UnityEngine;

public class vehicleScript : MonoBehaviour
{
    public float speed = 10f;
    public Transform player;

    public bool canMove = true;

    [Header("Movement")]
    public bool forward = false;

    [Header("Detection")]
    public float detectDistance = 3f;
    public float sphereRadius = 1f;
    public LayerMask bikeLayer;

    public Transform body;

    [Header("Engine Sound")]
    AudioSource engineAudio;
    public float minPitch = 0.8f;
    public float maxPitch = 1.8f;
    public float pitchSmoothSpeed = 3f;

    private float currentAudioSpeed = 0f;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Biker").transform;
        engineAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        DetectPlayer();

        Vector3 moveDirection = forward ? Vector3.forward : Vector3.back;

        if (canMove)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }

        if (transform.position.z < player.position.z - 10f)
        {
            Destroy(gameObject);
        }

        if (forward)
        {
            body.rotation = Quaternion.Euler(-90f, 180f, 0f);
        }

        UpdateEngineSound();
    }

    void UpdateEngineSound()
    {
        if (engineAudio == null) return;

        // Gradually increase/decrease fake speed for audio
        float targetSpeed = canMove ? speed : 0f;

        currentAudioSpeed = Mathf.Lerp(
            currentAudioSpeed,
            targetSpeed,
            Time.deltaTime * 2f
        );

        float speedPercent = currentAudioSpeed / speed;

        float targetPitch = Mathf.Lerp(
            minPitch,
            maxPitch,
            speedPercent
        );

        engineAudio.pitch = Mathf.Lerp(
            engineAudio.pitch,
            targetPitch,
            Time.deltaTime * pitchSmoothSpeed
        );

        engineAudio.volume = Mathf.Lerp(
            0.3f,
            1f,
            speedPercent
        );
    }

    void DetectPlayer()
    {
        RaycastHit hit;

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 direction = forward ? Vector3.forward : Vector3.back;

        if (Physics.SphereCast(origin, sphereRadius, direction, out hit, detectDistance, bikeLayer))
        {
            canMove = true;

            if (hit.collider.CompareTag("Player") || hit.collider.CompareTag("Biker") || hit.collider.CompareTag("obstacle"))
            {
                canMove = false;
            }
        }
        else
        {
            canMove = true;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 direction = forward ? Vector3.forward : Vector3.back;
        Vector3 end = origin + direction * detectDistance;

        Gizmos.DrawWireSphere(origin, sphereRadius);
        Gizmos.DrawWireSphere(end, sphereRadius);
        Gizmos.DrawLine(origin, end);
    }
}