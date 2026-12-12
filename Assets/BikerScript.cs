using System.Collections;
using UnityEngine;

public class BikerScript : MonoBehaviour
{
    Rigidbody rb;
    CapsuleCollider col;
    Animator bikerAnim;

    public float upwardForce = 6f;
    public float forwardMultiplier = 0.5f;

    public bool falling = false;
    public Transform armature;
    public Transform bike, bikerPos;

    public float walkSpeed = 2f;
    bool walkingToBike = false;
    CameraScript cam;
    public bool isNpc;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        bikerAnim = GetComponent<Animator>();

        bikerAnim.applyRootMotion = false;
        cam = FindAnyObjectByType<CameraScript>();

    }

    void Update()
    {
        if (walkingToBike)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                bike.position,
                walkSpeed * Time.deltaTime
            );

            transform.LookAt(new Vector3(bike.position.x, transform.position.y, bike.position.z));

            if (Vector3.Distance(transform.position, bike.position) < 2f)
            {
                GetOnBike();
                walkingToBike = false;
            }
        }
    }

    public void Crash(float bikeSpeed, Vector3 bikeForward)
    {
        falling = true;
        transform.SetParent(null);
        cam.crashCam = true;
        bikerAnim.SetTrigger("crash");

        rb.isKinematic = false;
        col.enabled = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.ResetCenterOfMass();

        rb.AddForce(Vector3.up * upwardForce, ForceMode.Impulse);
        Vector3 flatForward = new Vector3(bikeForward.x, 0, bikeForward.z).normalized;
        rb.AddForce(flatForward * bikeSpeed * forwardMultiplier, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (falling && collision.gameObject.tag == "ground")
        {
            cam.crashCam = false;
            bikerAnim.SetTrigger("hitGround");

            falling = false;
            transform.rotation = Quaternion.identity;
            StartCoroutine(GetUp());
        }
    }

    IEnumerator GetUp()
    {
        yield return new WaitForSeconds(3f);

        Vector3 pos = transform.position;
        pos.z += 5f;
        transform.position = pos;

        rb.isKinematic = true;
        bikerAnim.SetTrigger("getUp");
        rb.isKinematic = false;

        yield return new WaitForSeconds(4.5f);

        bikerAnim.SetTrigger("walkToBike");
        walkingToBike = true;
    }

    void GetOnBike()
    {
        if (isNpc)
        {
            bike.GetComponent<NPCBike>().ResetPosition();
        }
        else
        {
            bike.GetComponent<PlayerScript>().ResetPosition();
        }
            
        transform.rotation = Quaternion.identity;
        transform.SetParent(bike);
        transform.position = bikerPos.position;
        bikerAnim.SetTrigger("getOn");
    }


}