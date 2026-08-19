// using UnityEngine;

// public class ColliderAngularSize : MonoBehaviour
// {
//     public Camera vrCamera;   // Assign VR camera
//     private Collider col;

//     void Start()
//     {
//         col = GetComponent<Collider>();
//         if (vrCamera == null)
//             vrCamera = Camera.main;

//         Invoke(nameof(LogAngularSize), 5f);
//     }

//     void LogAngularSize()
//     {
//         if (col == null || vrCamera == null) return;

//         Bounds b = col.bounds;
//         Vector3 center = b.center;
//         float distance = Vector3.Distance(vrCamera.transform.position, center);

//         // Get the 8 corners of the world-space AABB
//         Vector3 ext = b.extents;
//         Vector3[] corners = new Vector3[8];
//         int i = 0;
//         for (int sx = -1; sx <= 1; sx += 2)
//             for (int sy = -1; sy <= 1; sy += 2)
//                 for (int sz = -1; sz <= 1; sz += 2)
//                     corners[i++] = center + new Vector3(sx * ext.x, sy * ext.y, sz * ext.z);

//         // Project each corner onto the camera's ACTUAL current right/up vectors
//         // This automatically accounts for any rig rotation (e.g. XR Origin at -90 Y)
//         Vector3 camRight = vrCamera.transform.right;
//         Vector3 camUp = vrCamera.transform.up;

//         float minRight = float.MaxValue, maxRight = float.MinValue;
//         float minUp = float.MaxValue, maxUp = float.MinValue;

//         foreach (var corner in corners)
//         {
//             Vector3 rel = corner - center;
//             float r = Vector3.Dot(rel, camRight);
//             float u = Vector3.Dot(rel, camUp);
//             if (r < minRight) minRight = r;
//             if (r > maxRight) maxRight = r;
//             if (u < minUp) minUp = u;
//             if (u > maxUp) maxUp = u;
//         }

//         float visualWidth = maxRight - minRight;
//         float visualHeight = maxUp - minUp;

//         float horizontalAngle = 2f * Mathf.Atan((visualWidth / 2f) / distance) * Mathf.Rad2Deg;
//         float verticalAngle = 2f * Mathf.Atan((visualHeight / 2f) / distance) * Mathf.Rad2Deg;

//         string colliderObjectName = gameObject.name;
//         string parentObjectName = transform.parent != null ? transform.parent.name : "No Parent";

//         Debug.Log(
//             "AOI: " + colliderObjectName +
//             //" | Visual Size (camera-relative): (" + visualWidth.ToString("F3") + ", " + visualHeight.ToString("F3") + ")" +
//             " | Distance: " + distance.ToString("F2") + " m" +
//             " | Horizontal Angle: " + horizontalAngle.ToString("F2") + "°" +
//             " | Vertical Angle: " + verticalAngle.ToString("F2") + "°"
//         );
//     }
// }

/////////this new code includes the edge to edge as well
/// 
using UnityEngine;

public class ColliderAngularSize : MonoBehaviour
{
    public Camera vrCamera;   // Assign VR camera
    private Collider col;

    void Start()
    {
        col = GetComponent<Collider>();
        if (vrCamera == null)
            vrCamera = Camera.main;

        Invoke(nameof(LogAngularSize), 5f);
    }

    void LogAngularSize()
    {
        if (col == null || vrCamera == null) return;

        Bounds b = col.bounds;
        Vector3 center = b.center;
        float distance = Vector3.Distance(vrCamera.transform.position, center);

        // Get the 8 corners of the world-space AABB
        Vector3 ext = b.extents;
        Vector3[] corners = new Vector3[8];
        int i = 0;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    corners[i++] = center + new Vector3(sx * ext.x, sy * ext.y, sz * ext.z);

        // Camera's actual current right/up vectors
        // This automatically accounts for any rig rotation (e.g. XR Origin at -90 Y)
        Vector3 camRight = vrCamera.transform.right;
        Vector3 camUp = vrCamera.transform.up;
        Vector3 camPos = vrCamera.transform.position;

        float minRight = float.MaxValue, maxRight = float.MinValue;
        float minUp = float.MaxValue, maxUp = float.MinValue;

        foreach (var corner in corners)
        {
            Vector3 rel = corner - center;
            float r = Vector3.Dot(rel, camRight);
            float u = Vector3.Dot(rel, camUp);

            if (r < minRight) minRight = r;
            if (r > maxRight) maxRight = r;
            if (u < minUp) minUp = u;
            if (u > maxUp) maxUp = u;
        }

        float visualWidth = maxRight - minRight;
        float visualHeight = maxUp - minUp;

        float horizontalAngle = 2f * Mathf.Atan((visualWidth / 2f) / distance) * Mathf.Rad2Deg;
        float verticalAngle = 2f * Mathf.Atan((visualHeight / 2f) / distance) * Mathf.Rad2Deg;

        // --- Reconstruct TRUE top-left / bottom-right silhouette points from extremal projections ---
        // (guaranteed diagonal >= horizontal/vertical, unlike searching among the 8 raw box corners)
        Vector3 topLeftPoint = center + (minRight * camRight) + (maxUp * camUp);
        Vector3 bottomRightPoint = center + (maxRight * camRight) + (minUp * camUp);

        Vector3 dirToTopLeft = topLeftPoint - camPos;
        Vector3 dirToBottomRight = bottomRightPoint - camPos;

        float edgeToEdgeAngle = Vector3.Angle(dirToTopLeft, dirToBottomRight);

        string colliderObjectName = gameObject.name;
        string parentObjectName = transform.parent != null ? transform.parent.name : "No Parent";

        Debug.Log(
            "AOI: " + colliderObjectName +
            " | Distance: " + distance.ToString("F2") + " m" +
            " | Horizontal Angle: " + horizontalAngle.ToString("F2") + "°" +
            " | Vertical Angle: " + verticalAngle.ToString("F2") + "°" +
            " | Edge-to-Edge (TL-BR) Angle: " + edgeToEdgeAngle.ToString("F2") + "°"
        );
    }
}