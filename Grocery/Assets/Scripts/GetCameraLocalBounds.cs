using UnityEngine;

public class GetCameraLocalBounds : MonoBehaviour
{
    void Start()
    {
        Camera cam = Camera.main;
        float distance = 1.04f;  // exact sphere distance
        
        // Get screen corners in LOCAL camera space
        Vector3 bottomLeft  = cam.transform.InverseTransformPoint(
            cam.ScreenToWorldPoint(new Vector3(0, 0, distance)));
            
        Vector3 bottomRight = cam.transform.InverseTransformPoint(
            cam.ScreenToWorldPoint(new Vector3(Screen.width, 0, distance)));
            
        Vector3 topLeft     = cam.transform.InverseTransformPoint(
            cam.ScreenToWorldPoint(new Vector3(0, Screen.height, distance)));
            
        Vector3 topRight    = cam.transform.InverseTransformPoint(
            cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, distance)));

        Debug.Log($"Bottom Left  (local): X={bottomLeft.x:F4},  Y={bottomLeft.y:F4}");
        Debug.Log($"Bottom Right (local): X={bottomRight.x:F4}, Y={bottomRight.y:F4}");
        Debug.Log($"Top Left     (local): X={topLeft.x:F4},     Y={topLeft.y:F4}");
        Debug.Log($"Top Right    (local): X={topRight.x:F4},    Y={topRight.y:F4}");
        
        Debug.Log($"FOV: {cam.fieldOfView}");
        Debug.Log($"Aspect: {cam.aspect}");
    }
}