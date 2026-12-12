using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [Header("Side Movement")]
    public float moveSpeed = 5f;
    public float horizontalLimit = 4f;

    [Header("Forward Movement")]
    public float currentSpeed = 0f;
    public float acceleration = 15f;
    public float brakeForce = 25f;
    public float naturalDeceleration = 5f;
    public float maxSpeed = 40f;

    [Header("Bike Tyres")]
    public Transform frontTyre;
    public Transform backTyre;
    public float tyreRotationMultiplier = 6f;

    [Header("Animator")]
    public Animator biker;
    Animator bike;

    public BikerScript bikerScript;

    public bool riding = true;

    Rigidbody rb;

    Transform bikerObject;

    [Header("Obstacle Detection")]
    public float rayDistance = 3f;
    public LayerMask obstacleLayer;
    Vector3 bikerOffset;

    CurveController curve;

    [Header("Attack")]
    public float attackDistance = 2f;
    public float attackCooldown = 1f;

    private float attackTimer = 0f;

    [Header("Nearby NPCs")]
    public Transform[] npcBikes; // assign in inspector or fill dynamically

    public bool movable = true;

    [Header("Engine Sound")]
    AudioSource engineAudio;
    public float minPitch = 0.8f;
    public float maxPitch = 2f;
    public float pitchSmoothSpeed = 5f;

    [Header("Crash Sound")]
    public AudioSource hitAudio;


    private void Start()
    {
        bike = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        bikerObject = bikerScript.transform;

        bikerOffset = bikerObject.position - transform.position;
        curve = FindAnyObjectByType<CurveController>();
        engineAudio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (riding)
        {
            HandleSideMovement();
            HandleForwardMovement();
            RotateTyres();
            UpdateAnimation();
            CheckObstacle();

            FollowBike();
            HandleAttack();
        }
        UpdateEngineSound();

        moveSpeed = currentSpeed / maxSpeed * 20;
    }

    void UpdateEngineSound()
    {
        if (engineAudio == null) return;

        // Convert speed to 0-1 range
        float speedPercent = currentSpeed / maxSpeed;

        // Target pitch based on speed
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speedPercent);

        // Smooth pitch change
        engineAudio.pitch = Mathf.Lerp(
            engineAudio.pitch,
            targetPitch,
            Time.deltaTime * pitchSmoothSpeed
        );

        // Optional volume scaling
        engineAudio.volume = Mathf.Lerp(0.3f, 1f, speedPercent);
    }


    void HandleAttack()
    {

        attackTimer -= Time.deltaTime;

        if (Input.GetKeyDown(KeyCode.K) && attackTimer <= 0f)
        {
            Transform closestNPC = null;
            float closestDistance = Mathf.Infinity;

            // Find closest NPC
            foreach (Transform npc in npcBikes)
            {
                if (npc == null) continue;

                float dist = Vector3.Distance(transform.position, npc.position);

                if (dist < closestDistance && dist <= attackDistance)
                {
                    closestDistance = dist;
                    closestNPC = npc;
                }
            }


            if (closestNPC != null)
            {
                // Determine side using dot product
                Vector3 localPos = transform.InverseTransformPoint(closestNPC.position);

                bool punchRight = localPos.x > 0;

                if (biker != null)
                {
                    if (punchRight)
                        biker.SetTrigger("punchRight");
                    else
                        biker.SetTrigger("punchLeft");
                }
            }
            else
            {
                // No NPC nearby → default attack (optional)
                biker.SetTrigger("punchRight");
            }

            attackTimer = attackCooldown;
        }
    }

    void FollowBike()
    {
        if (bikerObject == null) return;

        Vector3 pos = bikerObject.position;
        pos.z = transform.position.z + bikerOffset.z;

        bikerObject.position = pos;
    }

    void HandleSideMovement()
    {
        if (movable)
        {
            float moveInput = Input.GetAxis("Horizontal");
            float forwardInput = Input.GetAxis("Vertical");

            if (forwardInput > 0 || currentSpeed > 0.1f)
            {
                // Player control
                float playerMove = moveInput * moveSpeed;

                // Curve force (THIS is the illusion magic)
                float curveForce = 0f;

                if (curve != null)
                {
                    curveForce = -curve.sidewayStrength * currentSpeed * 50f;
                }

                // Combine both
                float finalMove = playerMove + curveForce;

                Vector3 move = new Vector3(finalMove, 0f, 0f);
                transform.Translate(move * Time.deltaTime);

                // Clamp position
                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x, -horizontalLimit, horizontalLimit);
                transform.position = pos;
            }
        }
    }

    void HandleForwardMovement()
    {
        float forwardInput = Input.GetAxis("Vertical");

        if (forwardInput > 0 && movable)
            currentSpeed += acceleration * Time.deltaTime;
        else if (forwardInput < 0)
            currentSpeed -= brakeForce * Time.deltaTime;
        else
            currentSpeed -= naturalDeceleration * Time.deltaTime;

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    void CheckObstacle()
    {
        RaycastHit hit;

        Vector3 origin = transform.position + Vector3.up * 0.5f; // slightly above ground
        Vector3 direction = transform.forward;

        Debug.DrawRay(origin, direction * rayDistance, Color.red);

        if (Physics.Raycast(origin, direction, out hit, rayDistance, obstacleLayer))
        {
            Crash();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "streetObject")
        {
            Crash();
        }
    }

    void RotateTyres()
    {
        float rotationAmount = currentSpeed * tyreRotationMultiplier * Time.deltaTime;

        if (frontTyre != null)
            frontTyre.Rotate(Vector3.right * rotationAmount, Space.Self);

        if (backTyre != null)
            backTyre.Rotate(Vector3.right * -rotationAmount, Space.Self);
    }

    void UpdateAnimation()
    {
        float moveInput = Input.GetAxis("Horizontal");

        if (currentSpeed <= 0.1f)
            moveInput = 0;

        if (biker != null && movable)
        {
            biker.SetFloat("Direction", moveInput);
            bike.SetFloat("Direction", moveInput);
        }
    }

    public void Crash()
    {
        if (currentSpeed > 20)
        {
            hitAudio.Play();
            riding = false;
            bike.enabled = false;
            bikerScript.Crash(currentSpeed, transform.forward);
            currentSpeed = 0;
            bikerObject.SetParent(null);
            rb.constraints = RigidbodyConstraints.None;

            rb.linearVelocity = transform.forward * currentSpeed;
            rb.AddTorque(new Vector3(Random.Range(-5f, 5f), 0, Random.Range(-5f, 5f)), ForceMode.Impulse);
        }
    }

    public void ResetPosition()
    {
        transform.position = new Vector3 (transform.position.x, 1.1f,transform.position.z);
        transform.rotation = Quaternion.identity;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        bike.enabled = true;
        riding = true;
    }

    public void Win()
    {
        movable = false;
        biker.SetTrigger("win");
    }
}