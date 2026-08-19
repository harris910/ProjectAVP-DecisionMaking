
// using UnityEngine;

// public class HCOColumnsScanner : MonoBehaviour
// {
//     [Header("Column References")]
//     public Transform xCol;
//     public Transform yCol;

//     [Header("Scan Settings")]
//     public float scanDistance = 2f;               // Distance in front of the camera
//     public float scanWidth = 1f;                  // Horizontal scan width in meters
//     public float scanHeight = 1f;                 // Vertical scan height in meters
//     public float scanTimePerCol = 2f;             // Time to complete a full scan for one column
//     public bool loopScan = true;

//     private Camera mainCam;
//     private float scanTimer = 0f;
//     private bool scanningX = true;

//     private Vector3 xColStartLocal, xColEndLocal;
//     private Vector3 yColStartLocal, yColEndLocal;

//     void Start()
//     {
//         mainCam = Camera.main;

//         // Define scan range relative to camera
//         Vector3 camFwd = mainCam.transform.forward;
//         Vector3 camRight = mainCam.transform.right;
//         Vector3 camUp = mainCam.transform.up;

//         Vector3 scanCenter = mainCam.transform.position + camFwd * scanDistance;

//         xColStartLocal = scanCenter - camRight * (scanWidth / 2f);
//         xColEndLocal   = scanCenter + camRight * (scanWidth / 2f);

//         yColStartLocal = scanCenter - camUp * (scanHeight / 2f);
//         yColEndLocal   = scanCenter + camUp * (scanHeight / 2f);

//         PositionColumn(xCol, xColStartLocal);
//         PositionColumn(yCol, yColStartLocal);
//     }

//     void Update()
//     {
//         if (mainCam == null) return;

//         scanTimer += Time.deltaTime;
//         float t = Mathf.Clamp01(scanTimer / scanTimePerCol);

//         if (scanningX)
//         {
//             Vector3 start = mainCam.transform.position + mainCam.transform.forward * scanDistance - mainCam.transform.right * (scanWidth / 2f);
//             Vector3 end   = mainCam.transform.position + mainCam.transform.forward * scanDistance + mainCam.transform.right * (scanWidth / 2f);
//             Vector3 currentPos = Vector3.Lerp(start, end, t);
//             PositionColumn(xCol, currentPos);

//             if (scanTimer >= scanTimePerCol)
//             {
//                 scanTimer = 0f;
//                 scanningX = false;
//                 if (!loopScan) xCol.gameObject.SetActive(false);
//             }
//         }
//         else
//         {
//             Vector3 start = mainCam.transform.position + mainCam.transform.forward * scanDistance - mainCam.transform.up * (scanHeight / 2f);
//             Vector3 end   = mainCam.transform.position + mainCam.transform.forward * scanDistance + mainCam.transform.up * (scanHeight / 2f);
//             Vector3 currentPos = Vector3.Lerp(start, end, t);
//             PositionColumn(yCol, currentPos);

//             if (scanTimer >= scanTimePerCol)
//             {
//                 scanTimer = 0f;
//                 scanningX = true;
//                 if (!loopScan) yCol.gameObject.SetActive(false);
//             }
//         }
//     }

//     void PositionColumn(Transform col, Vector3 position)
//     {
//         col.position = position;

//         // Always face camera flatly
//         col.rotation = Quaternion.LookRotation(mainCam.transform.forward);
//     }
// }
//----------------------------
using UnityEngine;

public class HCOColumnsScannerOLD : MonoBehaviour
{
    [Header("Column References")]
    public Transform xCol;
    public Transform yCol;

    [Header("Scan Settings")]
    public float scanDistance = 2f;               // Distance in front of the camera
    public float scanWidth = 1f;                  // Horizontal scan width in meters
    public float scanHeight = 1f;                 // Vertical scan height in meters
    public float scanTimePerCol = 2f;             // Time to complete a full scan for one column
    public bool loopScan = true;

    private Camera mainCam;
    private float scanTimer = 0f;
    private bool scanningX = true;

    private Vector3 xStartLocal, xEndLocal;
    private Vector3 yStartLocal, yEndLocal;

    void Start()
    {
        mainCam = Camera.main;
        UpdateScanPositions();
    }

    void Update()
    {
        if (mainCam == null) return;

        scanTimer += Time.deltaTime;
        float t = Mathf.Clamp01(scanTimer / scanTimePerCol);

        // Keep scan plane aligned to horizontal/vertical regardless of camera tilt
        Vector3 camPos = mainCam.transform.position;
        Vector3 forward = mainCam.transform.forward;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        Vector3 up = Vector3.Cross(forward, right).normalized;

        Vector3 scanCenter = camPos + forward * scanDistance;

        if (scanningX)
        {
            Vector3 start = scanCenter - right * (scanWidth / 2f);
            Vector3 end = scanCenter + right * (scanWidth / 2f);
            Vector3 currentPos = Vector3.Lerp(start, end, t);
            PositionColumn(xCol, currentPos, forward);

            if (scanTimer >= scanTimePerCol)
            {
                scanTimer = 0f;
                scanningX = false;
                if (!loopScan) xCol.gameObject.SetActive(false);
            }
            else
            {
                // Keep YCol in idle position
                PositionColumn(yCol, scanCenter - up * (scanHeight / 2f), forward);
            }
        }
        else
        {
            Vector3 start = scanCenter - up * (scanHeight / 2f);
            Vector3 end = scanCenter + up * (scanHeight / 2f);
            Vector3 currentPos = Vector3.Lerp(start, end, t);
            PositionColumn(yCol, currentPos, forward);

            if (scanTimer >= scanTimePerCol)
            {
                scanTimer = 0f;
                scanningX = true;
                if (!loopScan) yCol.gameObject.SetActive(false);
            }
            else
            {
                // Keep XCol in idle position
                PositionColumn(xCol, scanCenter - right * (scanWidth / 2f), forward);
            }
        }
    }

    void UpdateScanPositions()
    {
        Vector3 camPos = mainCam.transform.position;
        Vector3 camFwd = mainCam.transform.forward;
        Vector3 camRight = mainCam.transform.right;
        Vector3 camUp = mainCam.transform.up;

        Vector3 scanCenter = camPos + camFwd * scanDistance;

        xStartLocal = scanCenter - camRight * (scanWidth / 2f);
        xEndLocal = scanCenter + camRight * (scanWidth / 2f);

        yStartLocal = scanCenter - camUp * (scanHeight / 2f);
        yEndLocal = scanCenter + camUp * (scanHeight / 2f);
    }

    void PositionColumn(Transform col, Vector3 position, Vector3 faceDirection)
    {
        col.position = position;
        col.rotation = Quaternion.LookRotation(faceDirection);
    }
    
    public float GetHorizontalAngleTo(Transform target)
    {
        Vector3 toTarget = (target.position - mainCam.transform.position).normalized;
        Vector3 forward = mainCam.transform.forward;
        Vector3 right = mainCam.transform.right;

        float angle = Vector3.SignedAngle(forward, toTarget, Vector3.up); // Horizontal (around Y)
        return angle;
    }

    public float GetVerticalAngleTo(Transform target)
    {
        Vector3 toTarget = (target.position - mainCam.transform.position).normalized;
        Vector3 forward = mainCam.transform.forward;
        Vector3 right = mainCam.transform.right;

        Vector3 forwardFlat = Vector3.ProjectOnPlane(forward, right).normalized;
        Vector3 toTargetFlat = Vector3.ProjectOnPlane(toTarget, right).normalized;

        float angle = Vector3.SignedAngle(forwardFlat, toTargetFlat, mainCam.transform.right); // Vertical (around X)
        return angle;
    }


}
