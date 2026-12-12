using UnityEngine;
using UnityEngine.UIElements;

public class NPCBike : MonoBehaviour
{
    [Header("Movement")]
    public float currentSpeed = 0f;
    public float maxSpeed = 30f;
    public float acceleration = 10f;
    public float brakeForce = 20f;

    [Header("Steering")]
    public float sideMoveSpeed = 5f;
    public float horizontalLimit = 4f;

    [Header("Detection")]
    public float forwardRayDistance = 5f;
    public float sideRayDistance = 2f;
    public LayerMask obstacleLayer;

    private bool obstacleAhead;
    private bool obstacleLeft;
    private bool obstacleRight;

    private float targetSide = 0f; // -1 = left, 1 = right

    [Header("Speed Variations")]
    public float[] speedLevels = new float[4] { 15f, 20f, 25f, 30f };

    private float targetMaxSpeed;
    private float speedChangeTimer;

    [Header("Animation")]
    public Animator bikeAnimator;
    public Animator bikerAnimator;

    private float currentDirection = 0f; // smooth value

    private float moveDirection = 0f; // actual movement direction

    public int health = 2;

    public bool riding;

    public BikerScript bikerScript;
    public Transform bikerObject;
    Rigidbody rb;

    [Header("Engine Sound")]
    AudioSource engineAudio;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;
    public float pitchSmoothSpeed = 5f;



    void Start()
    {
        PickNewSpeed();
        riding = true;
        rb = GetComponent<Rigidbody>(); 
        engineAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (riding)
        {
            DetectObstacles();
            HandleMovement();
            HandleSteering();

            speedChangeTimer -= Time.deltaTime;

            if (speedChangeTimer <= 0f)
            {
                PickNewSpeed();
            }
            
        }
        // Clamp main object
        transform.position = new Vector3(
            transform.position.x,
            Mathf.Max(transform.position.y, 1f),
            transform.position.z
        );
        /**
        // Clamp biker object
        bikerObject.position = new Vector3(
            bikerObject.position.x,
            Mathf.Max(bikerObject.position.y, 0f),
            bikerObject.position.z
        );**/
        UpdateEngineSound();
    }

    // ---------------- DETECTION ----------------
    void UpdateEngineSound()
    {
        if (engineAudio == null) return;

        float speedPercent = currentSpeed / maxSpeed;

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedPercent);

        engineAudio.pitch = Mathf.Lerp(
            engineAudio.pitch,
            targetPitch,
            Time.deltaTime * pitchSmoothSpeed
        );

        engineAudio.volume = Mathf.Lerp(0.3f, 1f, speedPercent);
    }

    void DetectObstacles()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        obstacleAhead = Physics.Raycast(origin, transform.forward, forwardRayDistance, obstacleLayer);
        obstacleLeft = Physics.Raycast(origin, -transform.right, sideRayDistance, obstacleLayer);
        obstacleRight = Physics.Raycast(origin, transform.right, sideRayDistance, obstacleLayer);

        // Debug rays
        Debug.DrawRay(origin, transform.forward * forwardRayDistance, Color.red);
        Debug.DrawRay(origin, -transform.right * sideRayDistance, Color.blue);
        Debug.DrawRay(origin, transform.right * sideRayDistance, Color.green);
    }

    void PickNewSpeed()
    {
        targetMaxSpeed = speedLevels[Random.Range(0, speedLevels.Length)];
        speedChangeTimer = Random.Range(3f, 7f);
    }



    // ---------------- MOVEMENT ----------------

    public void Hurt()
    {
        health--;
        if (health <= 0)
        {
            Crash();
        }
        else
        {
            bikerAnimator.SetTrigger("hit");
        }
    }

    public void Crash()
    {
        riding = false;
        bikeAnimator.enabled = false;
        bikerScript.Crash(currentSpeed, transform.forward);
        currentSpeed = 0;
        bikerObject.SetParent(null);
        rb.constraints = RigidbodyConstraints.None;

        rb.linearVelocity = transform.forward * currentSpeed;
        rb.AddTorque(new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f)), ForceMode.Impulse);
    }

    void HandleMovement()
    {
        // Smoothly adjust maxSpeed toward target
        maxSpeed = Mathf.Lerp(maxSpeed, targetMaxSpeed, Time.deltaTime * 1.5f);

        if (obstacleAhead)
        {
            currentSpeed -= brakeForce * Time.deltaTime;
        }
        else
        {
            currentSpeed += acceleration * Time.deltaTime;
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    // ---------------- STEERING ----------------
    public void ResetPosition()
    {
        transform.position = new Vector3(transform.position.x, 1.1f, transform.position.z);
        transform.rotation = Quaternion.identity;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        bikeAnimator.enabled = true;
        riding = true;
    }
    void HandleSteering()
    {
        if (obstacleAhead)
        {
            if (moveDirection == 0f) // only pick once
            {
                if (!obstacleLeft)
                    moveDirection = -1f;
                else if (!obstacleRight)
                    moveDirection = 1f;
            }
        }
        else
        {
            // Slowly return to center AFTER dodge
            moveDirection = Mathf.Lerp(moveDirection, 0f, Time.deltaTime * 2f);
        }

        // Apply movement using moveDirection (NOT targetSide)
        Vector3 move = new Vector3(moveDirection * sideMoveSpeed, 0f, 0f);
        transform.Translate(move * Time.deltaTime);

        // Clamp
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -horizontalLimit, horizontalLimit);
        transform.position = pos;

        // Animation uses smooth version
        currentDirection = Mathf.Lerp(currentDirection, moveDirection, Time.deltaTime * 5f);

        if (bikeAnimator != null)
            bikeAnimator.SetFloat("Direction", currentDirection);

        if (bikerAnimator != null)
            bikerAnimator.SetFloat("Direction", currentDirection);
    }
}