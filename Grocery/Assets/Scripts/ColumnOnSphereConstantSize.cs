using UnityEngine;

public class ColumnOnSphereConstantSize : MonoBehaviour
{
    public Transform cameraTransform;
    public float visualAngleDegrees = 5f; // How wide the object appears in degrees

    void LateUpdate()
    {
        if (!cameraTransform) return;

        // Face the camera
        transform.LookAt(cameraTransform);

        // Maintain constant size based on angular width
        float distance = Vector3.Distance(transform.position, cameraTransform.position);
        float angleRad = visualAngleDegrees * Mathf.Deg2Rad;

        float apparentSize = 2f * distance * Mathf.Tan(angleRad / 2f);
        Vector3 currentScale = transform.localScale;

        // Update scale to maintain apparent width, but preserve height ratio
        float heightRatio = currentScale.y / currentScale.x;
        transform.localScale = new Vector3(apparentSize, apparentSize * heightRatio, apparentSize);
    }
}
