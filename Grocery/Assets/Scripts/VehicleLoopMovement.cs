using UnityEngine;

public class VehicleLoopMovement : MonoBehaviour
{
    [Header("Path Settings")]
    public Vector3 startPos = new Vector3(3.2f, 0f, -46.21f);
    public float endZ = 58.4f;
    public float speed = 10f;     // movement speed in m/s
    public float rotationDuration = 1f; // time to rotate at endpoints

    private bool movingForward = true;
    private bool rotating = false;
    private Quaternion targetRotation;

    void Start()
    {
        // Initialize position and forward direction
        transform.position = startPos;
        transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    void Update()
    {
        if (rotating)
        {
            // Smoothly rotate towards target rotation
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 180f * Time.deltaTime / rotationDuration);
            if (Quaternion.Angle(transform.rotation, targetRotation) < 0.1f)
            {
                rotating = false;
            }
            return;
        }

        // Move forward in the facing direction
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Check bounds
        if (movingForward && transform.position.z >= endZ)
        {
            movingForward = false;
            StartRotation(180f); // rotate around Y axis
        }
        else if (!movingForward && transform.position.z <= startPos.z)
        {
            movingForward = true;
            StartRotation(0f);
        }
    }

    void StartRotation(float yAngle)
    {
        rotating = true;
        targetRotation = Quaternion.Euler(0, yAngle, 0);
    }
}
