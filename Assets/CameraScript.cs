using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;

    private Vector3 offset;

    public bool crashCam;

    public bool win;

    void Start()
    {
        if (target != null)
        {
            // Automatically calculate offset based on current position
            offset = transform.position - target.position;
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        if (!crashCam)
        {
            Vector3 desiredPosition = target.position + offset;

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );
        }
        else
        {
            Vector3 desiredPosition = target.position + offset;

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                smoothSpeed * Time.deltaTime
            );

            // keep camera distance fixed
            transform.position = target.position + offset;
        }

        if (win)
        {
            offset.z -= Time.deltaTime*2;
            offset.y += Time.deltaTime;
        }

        // transform.LookAt(target);
    }

    public void WinCam()
    {
        win = true;
    }
}