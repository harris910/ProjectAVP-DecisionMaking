using UnityEngine;

public class BallOnSphereConstantSize : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("The moving ball (must be a Sphere primitive)")]
    public Transform ball;

    [Tooltip("Radius of your spherical wall (match StimulusWall scale.x)")]
    public float radius = 5f;

    [Tooltip("The VR camera (your Main Camera under XR Origin)")]
    public Camera vrCamera;

    [Header("Control")]
    [Tooltip("Horizontal angle in degrees around the user")]
    [Range(0,360f)]
    public float yawDegrees = 0f;

    [Tooltip("Vertical angle in degrees (pitch)")]
    [Range(-90f, 90f)]
    public float pitchDegrees = 0f;

    // internal
    float _baseScale;
    float _worldRadius;
    float _targetPixelRadius;

    void Start()
    {
        // 1) Remember the ball's starting scale and compute its world-space radius
        _baseScale   = ball.localScale.x;
        _worldRadius = 0.5f * _baseScale;  // Unity sphere mesh has radius .5

        // 2) Move it to initial position & measure its pixel radius
        UpdateBallPosition();
        _targetPixelRadius = MeasurePixelRadius();
    }

    void Update()
    {
        // Only do dynamic resizing, not position update
        float curPixels = MeasurePixelRadius();
        if (curPixels > 0f)
        {
            float scaleFactor = _targetPixelRadius / curPixels;
            ball.localScale = Vector3.one * (_baseScale * scaleFactor);
        }
    }
    public void SetDirection(float yaw, float pitch)
    {
        yawDegrees = yaw;
        pitchDegrees = pitch;
        UpdateBallPosition();
    }

    void UpdateBallPosition()
    {
        float yawRad = Mathf.Deg2Rad * yawDegrees;
        float pitchRad = Mathf.Deg2Rad * pitchDegrees;

        Vector3 dir = new Vector3(
            Mathf.Sin(yawRad) * Mathf.Cos(pitchRad),
            Mathf.Sin(pitchRad),
            Mathf.Cos(yawRad) * Mathf.Cos(pitchRad)
        );

        ball.localPosition = dir * radius;
        //Debug.Log($"[BallPosition] Updated: yaw={yawDegrees}, pitch={pitchDegrees}, pos={ball.localPosition}");

    }

    float MeasurePixelRadius()
    {
        // project center and a point up by world-radius
        Vector3 worldCenter = ball.position;
        Vector3 worldEdge   = worldCenter + Vector3.up * _worldRadius;

        Vector3 pC = vrCamera.WorldToScreenPoint(worldCenter);
        Vector3 pE = vrCamera.WorldToScreenPoint(worldEdge);
        return Vector2.Distance(pC, pE);
    }
}
