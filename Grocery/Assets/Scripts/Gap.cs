using UnityEngine;

public class ColliderAngularGap : MonoBehaviour
{
    public Camera vrCamera;
    public Collider colliderA;
    public Collider colliderB;

    void Start()
    {
        if (vrCamera == null)
            vrCamera = Camera.main;

        Invoke(nameof(LogGap), 5f);
    }

    void LogGap()
    {
        if (colliderA == null || colliderB == null || vrCamera == null) return;

        Vector3 camPos = vrCamera.transform.position;
        Vector3 camRight = vrCamera.transform.right;
        Vector3 camForward = vrCamera.transform.forward;

        float minAngleA, maxAngleA;
        float minAngleB, maxAngleB;

        GetHorizontalAngleRange(colliderA, camPos, camRight, camForward, out minAngleA, out maxAngleA);
        GetHorizontalAngleRange(colliderB, camPos, camRight, camForward, out minAngleB, out maxAngleB);

        float angularGap;
        string order;

        if (maxAngleA <= minAngleB)
        {
            angularGap = minAngleB - maxAngleA;
            order = colliderA.name + " is left of " + colliderB.name;
        }
        else if (maxAngleB <= minAngleA)
        {
            angularGap = minAngleA - maxAngleB;
            order = colliderB.name + " is left of " + colliderA.name;
        }
        else
        {
            angularGap = 0f; // overlapping horizontally
            order = colliderA.name + " and " + colliderB.name + " overlap horizontally";
        }

        Debug.Log(
            "Gap Check: " + colliderA.name + " <-> " + colliderB.name +
            " | " + order +
            " | Horizontal Angular Gap: " + angularGap.ToString("F2") + "°"
        );
    }

    // Computes the min/max horizontal angle (camera azimuth, in degrees) 
    // spanned by a collider's world-space bounding box corners
    void GetHorizontalAngleRange(Collider col, Vector3 camPos, Vector3 camRight, Vector3 camForward,
                                  out float minAngle, out float maxAngle)
    {
        Bounds b = col.bounds;
        Vector3 center = b.center;
        Vector3 ext = b.extents;

        Vector3[] corners = new Vector3[8];
        int i = 0;
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
                for (int sz = -1; sz <= 1; sz += 2)
                    corners[i++] = center + new Vector3(sx * ext.x, sy * ext.y, sz * ext.z);

        minAngle = float.MaxValue;
        maxAngle = float.MinValue;

        foreach (var corner in corners)
        {
            Vector3 dir = corner - camPos;
            float rightComp = Vector3.Dot(dir, camRight);
            float fwdComp = Vector3.Dot(dir, camForward);

            float angle = Mathf.Atan2(rightComp, fwdComp) * Mathf.Rad2Deg;

            if (angle < minAngle) minAngle = angle;
            if (angle > maxAngle) maxAngle = angle;
        }
    }
}