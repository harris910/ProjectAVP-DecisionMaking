// using System.Collections.Generic;
// using System.IO;
// using UnityEngine;

// public class HCOSpherePositioner : MonoBehaviour
// {
//     [Header("References")]
//     public HCOColumnsScanner hcoScanner;
//     public GameObject spherePrefab;

//     [Header("Settings")]
//     public float sphereDistance = 10f;
//     public float startDelay = 5f;
//     public float angleThreshold = 0.5f;
//     public float sphereSize = 0.1f;
//     public Material sphereMaterial; 

//     [Header("Peak Frame Offsets")]
//     public int framesBeforePeakX = 5;
//     public int framesBeforePeakY = 1;

//     [Header("Auto-Save Settings")]
//     [Tooltip("Auto-save interval in seconds (0 = disabled)")]
//     public float autoSaveInterval = 30f;

//     private GameObject targetSphere;
//     private Camera mainCamera;

//     // Logging
//     private string logFilePath;
//     private string colliderLogFilePath;
//     private List<LogEntry> logEntries = new List<LogEntry>();
//     private List<ColliderLogEntry> colliderLogEntries = new List<ColliderLogEntry>();
//     private float startTime;
//     private float lastSaveTime;
//     private bool hasWrittenFinalLog = false;

//     // Scan tracking
//     private float prevHcoXAngle = float.NaN;
//     private float prevHcoYAngle = float.NaN;
//     private int currentScan = 1;
//     private int currentSegmentScanType = 1;

//     private List<int> currentPeakIndices = new List<int>();
//     private List<FrameData> currentSegmentFrames = new List<FrameData>();

//     // Pending values for sphere positioning
//     private float? pendingXAngle = null;
//     private float? pendingYAngle = null;
//     private Vector3 pendingXColPos = Vector3.zero;
//     private Vector3 pendingYColPos = Vector3.zero;

//     // Current sphere state (for logging)
//     private float currentSphereXAngle = float.NaN;
//     private float currentSphereYAngle = float.NaN;
//     private float currentSphereXPos = float.NaN;
//     private float currentSphereYPos = float.NaN;

//     private bool isActive = false;
//     private float lastFrameTime;

//     private struct FrameData
//     {
//         public float frameDeltaTime;
//         public float xAngle;
//         public float yAngle;
//         public Vector3 xColPos;
//         public Vector3 yColPos;
//         public int logEntryIndex;
//     }

//     public struct LogEntry
//     {
//         public float time;
//         public float frameDeltaTime;
//         public float hcoXAngle;
//         public float hcoYAngle;
//         public float hcoXPos;
//         public float hcoYPos;
//         public int scan;
//         public float sphereXAngle;
//         public float sphereYAngle;
//         public float sphereXPos;
//         public float sphereYPos;
//     }

//     private struct ColliderLogEntry
//     {
//         public float time;
//         public string object1;
//         public string object2;
//         public string object3;
//         public string object4;
//     }

//     // ─── Lifecycle ────────────────────────────────────────────────────────────

//     void OnEnable() => hasWrittenFinalLog = false;
//     void OnDisable() => WriteLogSafely();
//     void OnApplicationPause(bool paused) { if (paused) WriteLogSafely(); }
//     void OnApplicationFocus(bool focus) { if (!focus) WriteLogSafely(); }
//     void OnApplicationQuit() => WriteLogSafely();
//     void OnDestroy() => WriteLogSafely();

//     void Start()
//     {
//         mainCamera = Camera.main;

//         if (hcoScanner == null)
//             hcoScanner = FindObjectOfType<HCOColumnsScanner>();

//         // Create or instantiate sphere
//         if (spherePrefab == null)
//         {
//             targetSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
//             targetSphere.name = "HCO Target Sphere";
//             targetSphere.transform.localScale = Vector3.one * sphereSize;
//             // var renderer = targetSphere.GetComponent<Renderer>();
//             // if (renderer != null) renderer.material.color = Color.red;
//             var renderer = targetSphere.GetComponent<Renderer>();
//             if (renderer != null && sphereMaterial != null)
//                 renderer.material = sphereMaterial;
//         }
//         else
//         {
//             targetSphere = Instantiate(spherePrefab);
//             targetSphere.name = "HCO Target Sphere";
//             targetSphere.transform.localScale = Vector3.one * sphereSize;
//         }

//         targetSphere.transform.SetParent(mainCamera.transform);

//         startTime = Time.time;
//         lastFrameTime = Time.time;
//         lastSaveTime = Time.time;

//         logFilePath = Path.Combine(Application.persistentDataPath, "gaze_estimate.csv");
//         colliderLogFilePath = Path.Combine(Application.persistentDataPath, "collider_info.csv");

//         Invoke(nameof(ActivatePositioning), startDelay);
//         Debug.Log($"[HCOSpherePositioner] Starting after {startDelay}s. Log: {logFilePath}");
//     }

//     void ActivatePositioning()
//     {
//         isActive = true;
//         Debug.Log("[HCOSpherePositioner] Active — monitoring for peaks.");
//     }

//     // ─── Update ───────────────────────────────────────────────────────────────

//     void Update()
//     {
//         if (!isActive || mainCamera == null || hcoScanner == null) return;

//         try
//         {
//             float now = Time.time;
//             float elapsed = now - startTime;
//             float frameDeltaMs = (now - lastFrameTime) * 1000f;
//             lastFrameTime = now;

//             float hcoXAngle = float.NaN, hcoYAngle = float.NaN;
//             float hcoXPos = float.NaN, hcoYPos = float.NaN;

//             if (hcoScanner.xCol != null && hcoScanner.yCol != null)
//             {
//                 Vector3 toXCol = (hcoScanner.xCol.position - mainCamera.transform.position).normalized;
//                 Vector3 toYCol = (hcoScanner.yCol.position - mainCamera.transform.position).normalized;

//                 hcoXAngle = GetHorizontalAngle(toXCol, mainCamera);
//                 hcoYAngle = GetVerticalAngle(toYCol, mainCamera);
//                 hcoXPos = hcoScanner.xCol.localPosition.x;
//                 hcoYPos = hcoScanner.yCol.localPosition.y;
//             }

//             int previousScan = currentScan;
//             DetermineScanType(hcoXAngle, hcoYAngle);

//             int currentIndex = logEntries.Count;

//             FrameData frameData = new FrameData
//             {
//                 frameDeltaTime = frameDeltaMs,
//                 xAngle = hcoXAngle,
//                 yAngle = hcoYAngle,
//                 xColPos = hcoScanner.xCol != null ? hcoScanner.xCol.localPosition : Vector3.zero,
//                 yColPos = hcoScanner.yCol != null ? hcoScanner.yCol.localPosition : Vector3.zero,
//                 logEntryIndex = currentIndex
//             };
//             currentSegmentFrames.Add(frameData);

//             if (currentScan != currentSegmentScanType)
//             {
//                 ProcessCompletedSegment(currentSegmentScanType, currentIndex - 1);
//                 currentSegmentScanType = currentScan;
//                 currentSegmentFrames.Clear();
//                 currentSegmentFrames.Add(frameData);
//             }

//             logEntries.Add(new LogEntry
//             {
//                 time = elapsed,
//                 frameDeltaTime = frameDeltaMs,
//                 hcoXAngle = hcoXAngle,
//                 hcoYAngle = hcoYAngle,
//                 hcoXPos = hcoXPos,
//                 hcoYPos = hcoYPos,
//                 scan = currentScan,
//                 sphereXAngle = currentSphereXAngle,
//                 sphereYAngle = currentSphereYAngle,
//                 sphereXPos = currentSphereXPos,
//                 sphereYPos = currentSphereYPos
//             });

//             if (autoSaveInterval > 0 && (now - lastSaveTime) >= autoSaveInterval)
//             {
//                 WriteLog();
//                 lastSaveTime = now;
//                 Debug.Log($"[HCOSpherePositioner] Auto-saved at {elapsed:F2}s ({logEntries.Count} entries)");
//             }
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError($"[HCOSpherePositioner] Update exception: {ex.Message}\n{ex.StackTrace}");
//         }
//     }

//     // ─── Segment Processing ───────────────────────────────────────────────────

//     void ProcessCompletedSegment(int scanType, int lastFrameIndex)
//     {
//         if (currentSegmentFrames.Count == 0) return;

//         // Find peak frame (highest frame delta time)
//         int peakFrameIndex = 0;
//         float maxFrameTime = currentSegmentFrames[0].frameDeltaTime;
//         for (int i = 1; i < currentSegmentFrames.Count; i++)
//         {
//             if (currentSegmentFrames[i].frameDeltaTime > maxFrameTime)
//             {
//                 maxFrameTime = currentSegmentFrames[i].frameDeltaTime;
//                 peakFrameIndex = i;
//             }
//         }

//         int peakLogIndex = currentSegmentFrames[peakFrameIndex].logEntryIndex;
//         if (!currentPeakIndices.Contains(peakLogIndex))
//             currentPeakIndices.Add(peakLogIndex);

//         // Average two frames before peak for smoother estimate
//         int offsetA = Mathf.Max(0, peakFrameIndex - (scanType == 1 ? framesBeforePeakX : framesBeforePeakY));
//         int offsetB = Mathf.Max(0, offsetA - 1);

//         FrameData frameA = currentSegmentFrames[offsetA];
//         FrameData frameB = currentSegmentFrames[offsetB];

//         FrameData targetFrame = new FrameData
//         {
//             frameDeltaTime = (frameA.frameDeltaTime + frameB.frameDeltaTime) / 2f,
//             xAngle = (frameA.xAngle + frameB.xAngle) / 2f,
//             yAngle = (frameA.yAngle + frameB.yAngle) / 2f,
//             xColPos = (frameA.xColPos + frameB.xColPos) / 2f,
//             yColPos = (frameA.yColPos + frameB.yColPos) / 2f,
//             logEntryIndex = frameA.logEntryIndex
//         };

//         if (scanType == 1)
//         {
//             pendingXAngle = targetFrame.xAngle;
//             pendingXColPos = targetFrame.xColPos;
//             Debug.Log($"[HCOSpherePositioner] X captured: angle={pendingXAngle:F2}°, pos={pendingXColPos}");
//         }
//         else
//         {
//             pendingYAngle = targetFrame.yAngle;
//             pendingYColPos = targetFrame.yColPos;
//             Debug.Log($"[HCOSpherePositioner] Y captured: angle={pendingYAngle:F2}°, pos={pendingYColPos}");
//         }

//         if (pendingXAngle.HasValue && pendingYAngle.HasValue)
//         {
//             UpdateSpherePosition(pendingXAngle.Value, pendingYAngle.Value, pendingXColPos, pendingYColPos);
//             pendingXAngle = null;
//             pendingYAngle = null;
//         }
//     }

//     // ─── Scan Detection ───────────────────────────────────────────────────────

//     void DetermineScanType(float x, float y)
//     {
//         if (float.IsNaN(x) || float.IsNaN(y)) return;

//         if (float.IsNaN(prevHcoXAngle) || float.IsNaN(prevHcoYAngle))
//         {
//             prevHcoXAngle = x;
//             prevHcoYAngle = y;
//             currentScan = 1;
//             return;
//         }

//         float dx = Mathf.Abs(x - prevHcoXAngle);
//         float dy = Mathf.Abs(y - prevHcoYAngle);

//         if (dx > angleThreshold && dy <= angleThreshold)       currentScan = 1;
//         else if (dy > angleThreshold && dx <= angleThreshold)  currentScan = 2;
//         else if (dx > angleThreshold && dy > angleThreshold)   currentScan = dx > dy ? 1 : 2;

//         prevHcoXAngle = x;
//         prevHcoYAngle = y;
//     }

//     // ─── Sphere Positioning ───────────────────────────────────────────────────

//     void UpdateSpherePosition(float xAngle, float yAngle, Vector3 xColPos, Vector3 yColPos)
//     {
//         if (float.IsNaN(xAngle) || float.IsNaN(yAngle))
//         {
//             Debug.LogWarning("[HCOSpherePositioner] Invalid angles — sphere not updated.");
//             return;
//         }

//         currentSphereXAngle = xAngle;
//         currentSphereYAngle = yAngle;

//         float sphereX = xColPos.x;
//         float sphereY = yColPos.y;
//         float sphereZ = 1.04f;

//         currentSphereXPos = sphereX;
//         currentSphereYPos = sphereY;

//         Vector3 localPosition = new Vector3(sphereX, sphereY, sphereZ);
//         targetSphere.transform.localPosition = localPosition;

//         CastRayToSphere();

//         float distanceFromCamera = Vector3.Distance(mainCamera.transform.position, localPosition);
//         Debug.Log($"[HCOSpherePositioner] Sphere updated → local={localPosition}, dist={distanceFromCamera:F2}");
//     }

//     void CastRayToSphere()
//     {
//         Vector3 origin = mainCamera.transform.position;
//         Vector3 direction = (targetSphere.transform.position - origin).normalized;
//         float radius = 0.02f;
//         int layerMask = LayerMask.GetMask("Overlay UI");

//         RaycastHit[] hits = Physics.SphereCastAll(origin, radius, direction, Mathf.Infinity, layerMask);

//         colliderLogEntries.Add(new ColliderLogEntry
//         {
//             time = Time.time - startTime,
//             object1 = hits.Length > 0 ? hits[0].collider.name : "null",
//             object2 = hits.Length > 1 ? hits[1].collider.name : "null",
//             object3 = hits.Length > 2 ? hits[2].collider.name : "null",
//             object4 = hits.Length > 3 ? hits[3].collider.name : "null"
//         });
//     }

//     // ─── Angle Helpers ────────────────────────────────────────────────────────

//     float GetHorizontalAngle(Vector3 direction, Camera cam)
//     {
//         if (cam == null) return float.NaN;
//         Vector3 up = cam.transform.up;
//         Vector3 dirFlat = Vector3.ProjectOnPlane(direction, up);
//         Vector3 fwdFlat = Vector3.ProjectOnPlane(cam.transform.forward, up);
//         return Vector3.SignedAngle(fwdFlat, dirFlat, up);
//     }

//     float GetVerticalAngle(Vector3 direction, Camera cam)
//     {
//         if (cam == null) return float.NaN;
//         Vector3 right = cam.transform.right;
//         Vector3 dirVert = Vector3.ProjectOnPlane(direction, right).normalized;
//         Vector3 fwdVert = Vector3.ProjectOnPlane(cam.transform.forward, right).normalized;
//         return Vector3.SignedAngle(fwdVert, dirVert, right);
//     }

//     // ─── Logging ──────────────────────────────────────────────────────────────

//     void WriteLogSafely()
//     {
//         if (!hasWrittenFinalLog)
//         {
//             WriteLog();
//             hasWrittenFinalLog = true;
//         }
//     }

//     void WriteLog()
//     {
//         if (logEntries.Count < 2)
//         {
//             Debug.LogWarning("[HCOSpherePositioner] Not enough data to write log.");
//             return;
//         }

//         try
//         {
//             var lines = new List<string>
//             {
//                 $"Time(s),FrameDeltaTime_MS,HCO_X_Angle,HCO_Y_Angle,HCO_X_Pos,HCO_Y_Pos,Scan," +
//                 $"Sphere_X_Angle,Sphere_Y_Angle,Sphere_X_Pos,Sphere_Y_Pos"
//             };

//             foreach (var e in logEntries)
//             {
//                 lines.Add($"{e.time:F4},{e.frameDeltaTime:F3}," +
//                           $"{e.hcoXAngle:F4},{e.hcoYAngle:F4},{e.hcoXPos:F4},{e.hcoYPos:F4},{e.scan}," +
//                           $"{e.sphereXAngle:F4},{e.sphereYAngle:F4},{e.sphereXPos:F4},{e.sphereYPos:F4}");
//             }

//             File.WriteAllLines(logFilePath, lines);
//             Debug.Log($"[HCOSpherePositioner] Log saved: {logEntries.Count} entries → {logFilePath}");

//             WriteColliderLog();
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError($"[HCOSpherePositioner] Failed to write log: {ex.Message}");
//         }
//     }

//     void WriteColliderLog()
//     {
//         if (colliderLogEntries.Count == 0) return;

//         try
//         {
//             var lines = new List<string> { "Timestamp(s),Object1,Object2,Object3,Object4" };
//             foreach (var e in colliderLogEntries)
//                 lines.Add($"{e.time:F4},{e.object1},{e.object2},{e.object3},{e.object4}");

//             File.WriteAllLines(colliderLogFilePath, lines);
//             Debug.Log($"[HCOSpherePositioner] Collider log saved: {colliderLogEntries.Count} entries → {colliderLogFilePath}");
//         }
//         catch (System.Exception ex)
//         {
//             Debug.LogError($"[HCOSpherePositioner] Failed to write collider log: {ex.Message}");
//         }
//     }
// }