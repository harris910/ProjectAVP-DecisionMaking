// using System.Collections.Generic;
// using System.IO;
// using UnityEngine;
// using UnityEngine.XR;
// using UnityEngine.Rendering;
// using UnityEngine.XR.OpenXR;
// using UnityEngine.XR.OpenXR.Features.Interactions;
// using System.Diagnostics;
// using UnityEngine.InputSystem;
// using System;
// using System.Linq;
// using Unity.Profiling;

// public class DataLogger : MonoBehaviour
// {
//     [Header("References")]
//     public InputActionReference aButtonAction;
//     public HCOColumnsScanner hcoScanner;
//     public Transform stimulusBall;
//     public Transform sphereTransform; // Reference to your sphere
    
//     [Header("Auto-Save Settings")]
//     [Tooltip("Auto-save interval in seconds (0 = disabled)")]
//     public float autoSaveInterval = 30f; // Save every 30 seconds
    
//     private string logFilePath;
//     private List<LogEntry> logEntries = new List<LogEntry>();
//     private float startTime, lastFrameTime;
//     private float lastSaveTime; // Track when we last saved
//     private List<int> currentPeakIndices = new List<int>(); // Store peak indices for real-time access

//     private UnityEngine.XR.InputDevice eyeDevice;
//     private UnityEngine.XR.InputDevice hmdDevice;
//     private bool eyeDeviceInitialized = false;
//     private bool hmdDeviceInitialized = false;
//     private bool hasWrittenFinalLog = false; // Prevent duplicate writes

//     // Scan tracking
//     private float prevHcoXAngle = float.NaN;
//     private float prevHcoYAngle = float.NaN;
//     private int currentScan = 1;
//     private const float ANGLE_TOLERANCE = 0.5f;

//     // Savitzky-Golay filter parameters
//     private const int SAVGOL_WINDOW = 27;
//     private const int SAVGOL_ORDER = 2;

//     // ProfilerRecorders for performance metrics
//     private ProfilerRecorder mainThreadTimeRecorder;
//     private ProfilerRecorder cpuTotalFrameTimeRecorder;
//     private ProfilerRecorder cpuMainThreadFrameTimeRecorder;

//     // FrameTiming for GPU metrics
//     private FrameTiming[] frameTimings = new FrameTiming[1];

//     // Public LogEntry struct so other scripts can access it
//     public struct LogEntry
//     {
//         public float time;
//         public float frameDeltaTime;
//         public float hcoXAngle;
//         public float hcoYAngle;
//         public float sphereXAngle;
//         public float sphereYAngle;
//         public float spherePosX; // NEW: Sphere position X
//         public float spherePosY; // NEW: Sphere position Y
//         public float spherePosZ; // NEW: Sphere position Z
//         public int scan;
//         public float mainThreadProfilerMS;
//         public float cpuTotalFrameTimeMS;
//         public float cpuMainThreadFrameTimeMS;
//         public double frameTimingCpuFrameTimeMS;
//         public double frameTimingGpuFrameTimeMS;
//     }

//     void OnEnable()
//     {
//         if (aButtonAction != null)
//             aButtonAction.action.performed += OnAButtonPressed;
        
//         hasWrittenFinalLog = false;

//         // Initialize ProfilerRecorders
//         mainThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 9);
//         cpuTotalFrameTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Total Frame Time");
//         cpuMainThreadFrameTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time");
//     }

//     void OnDisable()
//     {
//         WriteLogSafely();

//         // Dispose ProfilerRecorders
//         mainThreadTimeRecorder.Dispose();
//         cpuTotalFrameTimeRecorder.Dispose();
//         cpuMainThreadFrameTimeRecorder.Dispose();
//     }

//     private void OnAButtonPressed(InputAction.CallbackContext context)
//     {
//         UnityEngine.Debug.Log("Input Action Triggered! (A Button on Quest / Pinch on Vision Pro)");
        
//         // Optional: Allow manual save trigger with button
//         WriteLog();
//         UnityEngine.Debug.Log($"[DataLogger] Manual save triggered. Entries: {logEntries.Count}");
//     }

//     void Start()
//     {
//         #if UNITY_VISIONOS
//         UnityEngine.Debug.Log("[DataLogger] Running on Apple Vision Pro");
//         #elif UNITY_ANDROID
//         UnityEngine.Debug.Log("[DataLogger] Running on Android (Quest)");
//         #endif

//         if (aButtonAction != null)
//         {
//             aButtonAction.action.Enable();
//         }
        
//         if (hcoScanner == null)
//             hcoScanner = FindAnyObjectByType<HCOColumnsScanner>();

//         // Validate sphere reference
//         if (sphereTransform == null)
//         {
//             UnityEngine.Debug.LogWarning("[DataLogger] Sphere Transform not assigned! Please assign it in the Inspector.");
//         }

//         startTime = Time.time;
//         lastFrameTime = Time.time;
//         lastSaveTime = Time.time; // Initialize save timer

//         // Add timestamp to filename to avoid overwriting
//         string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
//         logFilePath = Path.Combine(Application.persistentDataPath, $"gpu_gaze_log.csv");
        
//         UnityEngine.Debug.Log($"[DataLogger] Log path: {logFilePath}");
//         UnityEngine.Debug.Log($"[DataLogger] Auto-save enabled: {autoSaveInterval}s intervals");
//     }

//     void Update()
//     {
//         try
//         {
//             float now = Time.time;
//             float elapsed = now - startTime;
//             float frameDeltaMs = (now - lastFrameTime) * 1000f;
//             lastFrameTime = now;

//             if (!eyeDeviceInitialized)
//                 InitializeEyeDevice();
//             if (!hmdDeviceInitialized)
//                 InitializeHMDDevice();

//             Camera mainCam = Camera.main;
//             if (mainCam == null) return;

//             // Get HCO angles
//             float hcoXAngle = float.NaN;
//             float hcoYAngle = float.NaN;

//             if (hcoScanner != null && hcoScanner.xCol != null && hcoScanner.yCol != null)
//             {
//                 Vector3 toXCol = (hcoScanner.xCol.position - mainCam.transform.position).normalized;
//                 Vector3 toYCol = (hcoScanner.yCol.position - mainCam.transform.position).normalized;
                
//                 hcoXAngle = GetHorizontalAngle(toXCol, mainCam);
//                 hcoYAngle = GetVerticalAngle(toYCol, mainCam);
//             }

//             // Get Sphere angles AND position
//             float sphereXAngle = float.NaN;
//             float sphereYAngle = float.NaN;
//             float spherePosX = float.NaN;
//             float spherePosY = float.NaN;
//             float spherePosZ = float.NaN;

//             if (sphereTransform != null)
//             {
//                 Vector3 toSphere = (sphereTransform.position - mainCam.transform.position).normalized;
//                 sphereXAngle = GetHorizontalAngle(toSphere, mainCam);
//                 sphereYAngle = GetVerticalAngle(toSphere, mainCam);
                
//                 // Capture sphere position
//                 //old method
//                 // spherePosX = sphereTransform.position.x;
//                 // spherePosY = sphereTransform.position.y;
//                 // spherePosZ = sphereTransform.position.z;

//                 // NEW:
//                 // Vector3 localPos = mainCam.transform.InverseTransformPoint(sphereTransform.position);
//                 // spherePosX = localPos.x;
//                 // spherePosY = localPos.y;
//                 // spherePosZ = localPos.z;

//                 //fixing
//                 spherePosX = sphereTransform.localPosition.x;
//                 spherePosY = sphereTransform.localPosition.y;
//                 spherePosZ = sphereTransform.localPosition.z;
                
//             }

//             DetermineScanType(hcoXAngle, hcoYAngle);

//             // Get profiler metrics
//             float mainThreadProfilerMS = GetRecorderFrameAverage(mainThreadTimeRecorder) * 1e-6f; // nanoseconds to milliseconds
//             float cpuTotalFrameTimeMS = cpuTotalFrameTimeRecorder.LastValue * 1e-6f; // nanoseconds to milliseconds
//             float cpuMainThreadFrameTimeMS = cpuMainThreadFrameTimeRecorder.LastValue * 1e-6f; // nanoseconds to milliseconds

//             // Get FrameTiming metrics
//             double frameTimingCpuFrameTimeMS = 0.0;
//             double frameTimingGpuFrameTimeMS = 0.0;

//             FrameTimingManager.CaptureFrameTimings();
//             uint frameTimingsCount = FrameTimingManager.GetLatestTimings(1, frameTimings);
            
//             if (frameTimingsCount > 0)
//             {
//                 frameTimingCpuFrameTimeMS = frameTimings[0].cpuFrameTime;
//                 frameTimingGpuFrameTimeMS = frameTimings[0].gpuFrameTime;
//             }

//             LogEntry entry = new LogEntry
//             {
//                 time = elapsed,
//                 frameDeltaTime = frameDeltaMs,
//                 hcoXAngle = hcoXAngle,
//                 hcoYAngle = hcoYAngle,
//                 sphereXAngle = sphereXAngle,
//                 sphereYAngle = sphereYAngle,
//                 spherePosX = spherePosX,
//                 spherePosY = spherePosY,
//                 spherePosZ = spherePosZ,
//                 scan = currentScan,
//                 mainThreadProfilerMS = mainThreadProfilerMS,
//                 cpuTotalFrameTimeMS = cpuTotalFrameTimeMS,
//                 cpuMainThreadFrameTimeMS = cpuMainThreadFrameTimeMS,
//                 frameTimingCpuFrameTimeMS = frameTimingCpuFrameTimeMS,
//                 frameTimingGpuFrameTimeMS = frameTimingGpuFrameTimeMS
//             };
//             logEntries.Add(entry);

//             // AUTO-SAVE: Periodically save to disk
//             if (autoSaveInterval > 0 && (now - lastSaveTime) >= autoSaveInterval)
//             {
//                 WriteLog();
//                 lastSaveTime = now;
//                 UnityEngine.Debug.Log($"[DataLogger] Auto-save completed at {elapsed:F2}s. Entries: {logEntries.Count}");
//             }

//             string scanType = currentScan == 1 ? "XScan" : "YScan";
//             UnityEngine.Debug.Log($"Time:{elapsed:F2}s | FrameDelta:{frameDeltaMs:F2}ms | " +
//                                 $"HCO X:{hcoXAngle:F2}° Y:{hcoYAngle:F2}° | " +
//                                 $"Sphere X:{sphereXAngle:F2}° Y:{sphereYAngle:F2}° Pos:({spherePosX:F2},{spherePosY:F2},{spherePosZ:F2}) | Scan:{scanType}({currentScan})");
            
//             if (Time.frameCount % 30 == 0)
//                 UnityEngine.Debug.Log($"[DataLogger] Current logEntries.Count = {logEntries.Count}");
//         }
//         catch (System.Exception ex)
//         {
//             UnityEngine.Debug.LogError($"[DataLogger] Exception in Update: {ex.Message}\n{ex.StackTrace}");
//         }
//     }

//     // Helper method to calculate average from ProfilerRecorder
//     static float GetRecorderFrameAverage(ProfilerRecorder recorder)
//     {
//         var samplesCount = recorder.Capacity;
//         if (samplesCount == 0)
//             return 0;
        
//         float r = 0;
//         unsafe
//         {
//             var samples = stackalloc ProfilerRecorderSample[samplesCount];
//             recorder.CopyTo(samples, samplesCount);
//             for (var i = 0; i < samplesCount; ++i)
//                 r += samples[i].Value;
//             r /= samplesCount;
//         }
//         return r;
//     }

//     void DetermineScanType(float x, float y)
//     {
//         if (float.IsNaN(x) || float.IsNaN(y))
//             return;

//         if (float.IsNaN(prevHcoXAngle) || float.IsNaN(prevHcoYAngle))
//         {
//             prevHcoXAngle = x;
//             prevHcoYAngle = y;
//             currentScan = 1;
//             return;
//         }

//         float dx = Mathf.Abs(x - prevHcoXAngle);
//         float dy = Mathf.Abs(y - prevHcoYAngle);

//         if (dx > ANGLE_TOLERANCE && dy <= ANGLE_TOLERANCE)
//         {
//             currentScan = 1;
//         }
//         else if (dy > ANGLE_TOLERANCE && dx <= ANGLE_TOLERANCE)
//         {
//             currentScan = 2;
//         }
//         else if (dx > ANGLE_TOLERANCE && dy > ANGLE_TOLERANCE)
//         {
//             currentScan = (dx > dy) ? 1 : 2;
//         }

//         prevHcoXAngle = x;
//         prevHcoYAngle = y;
//     }

//     float GetHorizontalAngle(Vector3 direction, Camera cam)
//     {
//         if (cam == null) return float.NaN;
        
//         // Project direction onto camera's view plane (perpendicular to forward)
//         Vector3 forward = cam.transform.forward;
//         Vector3 right = cam.transform.right;
//         Vector3 up = cam.transform.up;
        
//         // Get direction vector from camera to target
//         Vector3 directionLocal = direction;
        
//         // Project onto camera's horizontal plane (using camera's right vector)
//         Vector3 directionInViewPlane = Vector3.ProjectOnPlane(directionLocal, up);
//         Vector3 forwardInViewPlane = Vector3.ProjectOnPlane(forward, up);
        
//         // Calculate signed angle in camera's local horizontal space
//         float angle = Vector3.SignedAngle(forwardInViewPlane, directionInViewPlane, up);
//         return angle;
//     }

//     float GetVerticalAngle(Vector3 direction, Camera cam)
//     {
//         if (cam == null) return float.NaN;
        
//         // Use camera's local axes
//         Vector3 forward = cam.transform.forward;
//         Vector3 right = cam.transform.right;
        
//         // Project both vectors onto the vertical plane (perpendicular to camera's right)
//         Vector3 forwardInVerticalPlane = Vector3.ProjectOnPlane(forward, right).normalized;
//         Vector3 directionInVerticalPlane = Vector3.ProjectOnPlane(direction, right).normalized;
        
//         // Calculate signed angle (positive = up, negative = down)
//         float angle = Vector3.SignedAngle(forwardInVerticalPlane, directionInVerticalPlane, right);
//         return angle;
//     }

//     void InitializeEyeDevice()
//     {
//         var devices = new List<UnityEngine.XR.InputDevice>();
//         InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.EyeTracking, devices);
        
//         if (devices.Count > 0)
//         {
//             eyeDevice = devices[0];
//             eyeDeviceInitialized = true;
//             UnityEngine.Debug.Log($"[DataLogger] Eye device initialized: {eyeDevice.name}");
//         }
//     }

//     void InitializeHMDDevice()
//     {
//         var devices = new List<UnityEngine.XR.InputDevice>();
//         InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HeadMounted, devices);
        
//         if (devices.Count > 0)
//         {
//             hmdDevice = devices[0];
//             hmdDeviceInitialized = true;
//             UnityEngine.Debug.Log($"[DataLogger] HMD device initialized: {hmdDevice.name}");
//         }
//     }

//     void OnApplicationPause(bool pauseStatus)
//     {
//         if (pauseStatus)
//         {
//             UnityEngine.Debug.Log("[DataLogger] OnApplicationPause (pausing). Writing logs...");
//             WriteLogSafely();
//         }
//     }

//     void OnApplicationFocus(bool hasFocus)
//     {
//         if (!hasFocus)
//         {
//             UnityEngine.Debug.Log("[DataLogger] OnApplicationFocus (lost focus). Writing logs...");
//             WriteLogSafely();
//         }
//     }
    
//     void OnApplicationQuit()
//     {
//         UnityEngine.Debug.Log("[DataLogger] OnApplicationQuit triggered. Writing logs...");
//         WriteLogSafely();
//     }

//     void OnDestroy()
//     {
//         UnityEngine.Debug.Log("[DataLogger] OnDestroy triggered. Writing logs...");
//         WriteLogSafely();
//     }

//     // Wrapper to prevent duplicate writes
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
//         UnityEngine.Debug.Log($"[DataLogger] Processing {logEntries.Count} entries...");

//         if (logEntries.Count < 2)
//         {
//             UnityEngine.Debug.LogWarning("[DataLogger] Not enough data to write.");
//             return;
//         }

//         try
//         {
//             List<float> smoothedFrameDelta = ApplySavitzkyGolayFilter(
//                 logEntries.Select(e => e.frameDeltaTime).ToList()
//             );
            
//             // Use raw frameDeltaTime for peak detection
//             List<int> peakIndices = DetectPeaksPerScanSegment(smoothedFrameDelta);
//             currentPeakIndices = peakIndices; // Store for real-time access by other scripts

//             List<string> csvLines = new List<string>();
//             // CSV HEADER with Sphere position columns
//             csvLines.Add("Time(s),FrameDeltaTime_MS,FrameDeltaTime_Smoothed_MS,HCO_X_Angle,HCO_Y_Angle,Sphere_X_Angle,Sphere_Y_Angle,Sphere_Pos_X,Sphere_Pos_Y,Sphere_Pos_Z,Scan,IsPeak,MainThread_Profiler_MS,CPU_Total_Frame_Time_MS,CPU_Main_Thread_Frame_Time_MS,FrameTiming_CPU_Frame_Time_MS,FrameTiming_GPU_Frame_Time_MS");

//             for (int i = 0; i < logEntries.Count; i++)
//             {
//                 LogEntry entry = logEntries[i];
//                 float smoothed = i < smoothedFrameDelta.Count ? smoothedFrameDelta[i] : float.NaN;
//                 int isPeak = peakIndices.Contains(i) ? 1 : 0;

//                 // CSV DATA with Sphere angles and position
//                 csvLines.Add($"{entry.time:F4},{entry.frameDeltaTime:F3},{smoothed:F3}," +
//                            $"{entry.hcoXAngle:F4},{entry.hcoYAngle:F4},{entry.sphereXAngle:F4},{entry.sphereYAngle:F4}," +
//                            $"{entry.spherePosX:F4},{entry.spherePosY:F4},{entry.spherePosZ:F4},{entry.scan},{isPeak}," +
//                            $"{entry.mainThreadProfilerMS:F3},{entry.cpuTotalFrameTimeMS:F3},{entry.cpuMainThreadFrameTimeMS:F3}," +
//                            $"{entry.frameTimingCpuFrameTimeMS:F3},{entry.frameTimingGpuFrameTimeMS:F3}");
//             }

//             File.WriteAllLines(logFilePath, csvLines);
//             UnityEngine.Debug.Log($"[DataLogger] ✓ Log saved successfully with {peakIndices.Count} peaks detected: {logFilePath}");
//             UnityEngine.Debug.Log($"[DataLogger] ✓ File size: {new FileInfo(logFilePath).Length} bytes");
//         }
//         catch (System.Exception ex)
//         {
//             UnityEngine.Debug.LogError($"[DataLogger] ✗ Failed to write log file: {ex.Message}\n{ex.StackTrace}");
//         }
//     }

//     List<float> ApplySavitzkyGolayFilter(List<float> data)
//     {
//         float[] coeffs = SavitzkyGolayCoefficients(SAVGOL_WINDOW, SAVGOL_ORDER);
//         List<float> smoothed = new List<float>();

//         int halfWindow = SAVGOL_WINDOW / 2;

//         for (int i = 0; i < data.Count; i++)
//         {
//             if (i < halfWindow || i >= data.Count - halfWindow)
//             {
//                 smoothed.Add(data[i]);
//             }
//             else
//             {
//                 float sum = 0f;
//                 for (int j = 0; j < SAVGOL_WINDOW; j++)
//                 {
//                     sum += coeffs[j] * data[i - halfWindow + j];
//                 }
//                 smoothed.Add(sum);
//             }
//         }

//         return smoothed;
//     }

//     float[] SavitzkyGolayCoefficients(int windowSize, int order)
//     {
//         float[] coeffs = new float[27]
//         {
//             -0.0246f, -0.0205f, -0.0164f, -0.0123f, -0.0082f, -0.0041f, 0.0000f,
//             0.0041f, 0.0082f, 0.0123f, 0.0164f, 0.0205f, 0.0246f, 0.0287f,
//             0.0287f, 0.0246f, 0.0205f, 0.0164f, 0.0123f, 0.0082f, 0.0041f,
//             0.0000f, -0.0041f, -0.0082f, -0.0123f, -0.0164f, -0.0205f
//         };
        
//         return coeffs;
//     }

//     // Uses RAW frameDeltaTime for peak detection
//     List<int> DetectPeaksPerScanSegment(List<float> smoothedData)
//     {
//         List<int> peakIndices = new List<int>();
//         List<ScanSegment> segments = new List<ScanSegment>();
        
//         if (logEntries.Count == 0) return peakIndices;

//         int segmentStart = 0;
//         int currentScanType = logEntries[0].scan;

//         for (int i = 1; i < logEntries.Count; i++)
//         {
//             if (logEntries[i].scan != currentScanType)
//             {
//                 segments.Add(new ScanSegment 
//                 { 
//                     scanType = currentScanType, 
//                     startIndex = segmentStart, 
//                     endIndex = i - 1 
//                 });
                
//                 segmentStart = i;
//                 currentScanType = logEntries[i].scan;
//             }
//         }
        
//         segments.Add(new ScanSegment 
//         { 
//             scanType = currentScanType, 
//             startIndex = segmentStart, 
//             endIndex = logEntries.Count - 1 
//         });

//         foreach (var segment in segments)
//         {
//             int peakIndex = segment.startIndex;
//             float maxValue = logEntries[peakIndex].frameDeltaTime; // USE RAW DATA

//             for (int i = segment.startIndex + 1; i <= segment.endIndex; i++)
//             {
//                 if (logEntries[i].frameDeltaTime > maxValue) // USE RAW DATA
//                 {
//                     maxValue = logEntries[i].frameDeltaTime;
//                     peakIndex = i;
//                 }
//             }

//             peakIndices.Add(peakIndex);
            
//             string scanTypeName = segment.scanType == 1 ? "XScan" : "YScan";
//             UnityEngine.Debug.Log($"[DataLogger] {scanTypeName} segment [{segment.startIndex}-{segment.endIndex}]: " +
//                                 $"Peak at index {peakIndex} with value {maxValue:F3}ms");
//         }

//         return peakIndices;
//     }

//     private struct ScanSegment
//     {
//         public int scanType;
//         public int startIndex;
//         public int endIndex;
//     }

//     // PUBLIC HELPER METHODS for other scripts to access
//     public List<LogEntry> GetLogEntries()
//     {
//         return logEntries;
//     }

//     public bool IsPeakAtIndex(int index)
//     {
//         return currentPeakIndices.Contains(index);
//     }
// }