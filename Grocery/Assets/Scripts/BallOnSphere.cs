using UnityEngine;

public class BallOnSphere : MonoBehaviour
{
    [Tooltip("Radius of the wall sphere (same as StimulusWall scale.x)")]
    public float radius = 5f;

    [Tooltip("The ball to move over the sphere")]
    public Transform ball;

    [Tooltip("Horizontal angle (degrees) around Y axis")]
    [Range(0,360)]
    public float yawDegrees = 0f;

    void Update()
    {
        // Convert yaw to radians
        float yawRad = Mathf.Deg2Rad * yawDegrees;

        // Compute direction vector in XZ plane
        Vector3 dir = new Vector3(
            Mathf.Sin(yawRad),
            0f,
            Mathf.Cos(yawRad)
        );

        // Position the ball at constant radius around the user
        ball.localPosition = dir * radius;
    }
}
