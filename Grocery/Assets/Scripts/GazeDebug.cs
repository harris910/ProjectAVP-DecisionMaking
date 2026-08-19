using UnityEngine;

public class GazeDebug : MonoBehaviour
{
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 20f))
        {
            Debug.Log("RAY HIT: " + hit.collider.gameObject.name);
        }
        else
        {
            Debug.Log("Ray hit nothing");
        }

        Debug.DrawRay(transform.position, transform.forward * 20f, Color.red);
    }
}