// using System.Collections.Generic;
// using System.IO;
// using UnityEngine;
// using UnityEngine.XR;
// using UnityEngine.Rendering;
// using UnityEngine.XR.OpenXR;
// using UnityEngine.XR.OpenXR.Features.Interactions;
// using System.Diagnostics;
// using UnityEngine.InputSystem;


// public class DataLoggerWorking2Aug : MonoBehaviour
// {
//     [Header("References")]
//     public InputActionReference aButtonAction;
//     public HCOColumnsScanner hcoScanner;
//     public GameObject xCylPrefab;
//     public GameObject yCylPrefab;
//     public Transform xColParent;
//     public Transform yColParent;
//     public int hcoAddCount = 2;
//     private bool buttonAPressed = false;

//     public Transform stimulusBall;
//     // public Transform gazeVisualizer;
//     private string logFilePath;
//     private List<string> logLines = new List<string>();
//     private float startTime, lastFrameTime;

//     //Revised private InputDevice eyeDevice;
//     private UnityEngine.XR.InputDevice eyeDevice;
//     private bool eyeDeviceInitialized = false;

//     // Render-based GPU frame timer
//     private Stopwatch frameTimer = new Stopwatch();
//     private float lastGpuFrameMs = 0f;

//     // Experimental Unity timing
//     private FrameTiming[] frameTimings = new FrameTiming[1];
//     private float gpuExperimentalMs = -1f;
//     private float frameDeltaTime = 0f;

//     // Other initialization variables
//     private int hcoCount = 0;
//     public GameObject hcoPrefab;
//     public Transform hcoOrigin;

//     void OnEnable()
//     {
//         RenderPipelineManager.endContextRendering += OnEndContextRendering;
//         frameTimer.Start();
//         if (aButtonAction != null)
//             aButtonAction.action.performed += OnAButtonPressed;
//     }

//     void OnDisable()
//     {
//         RenderPipelineManager.endContextRendering -= OnEndContextRendering;
//         WriteLog();

//         if (aButtonAction != null)
//             aButtonAction.action.performed -= OnAButtonPressed;

//     }

//     private void OnAButtonPressed(InputAction.CallbackContext context)
//     {
//         UnityEngine.Debug.Log("A Button Pressed!");
//         AddHCOs(20);
//         buttonAPressed = true;
//     }


//     void Start()
//     {

//         if (aButtonAction != null)
//         {
//             aButtonAction.action.Enable();
//         }

//         if (aButtonAction != null)
//         {
//             aButtonAction.action.performed += OnAButtonPressed;
//         }
//         if (hcoScanner == null)
//             hcoScanner = FindAnyObjectByType<HCOColumnsScanner>();



//         startTime = Time.time;
//         lastFrameTime = Time.time;

//         logFilePath = Path.Combine(Application.persistentDataPath, "gpu_gaze_log.csv");
//         logLines.Add("Time(s),CPU_DeltaTime(s),GPU_FrameTime_MS,GPU_EXPERIMENTAL_MS,FrameDeltaTime_MS," +
//                      "GazeOriginX,GazeOriginY,GazeOriginZ," +
//                      "GazeDirX,GazeDirY,GazeDirZ," +
//                      "HCO_X_Angle,HCO_Y_Angle," +
//                      "StimulusX,StimulusY,StimulusZ,HCO_Count,A_Button");

//         UnityEngine.Debug.Log($"[DataLogger] Log path: {logFilePath}");
//     }

//     void Update()
//     {
//         try
//         {
//             float now = Time.time;
//             float elapsed = now - startTime;
//             float cpuDt = now - lastFrameTime;
//             lastFrameTime = now;
//             if (!eyeDeviceInitialized)
//                 InitializeEyeDevice();
//             // if (!eyeDevice.isValid)
//             // {
//             //     InitializeEyeDevice();
//             //     return; // Wait until valid device is found before continuing
//             // }

//             Vector3 gazeOrigin = Vector3.zero;
//             Vector3 gazeDir = Vector3.zero;
//             bool gotGaze = false;

//             if (eyeDeviceInitialized &&
//                 eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazePosition, out gazeOrigin) &&
//                 eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazeRotation, out Quaternion gazeRot))
//             {
//                 gazeDir = (gazeRot * Vector3.forward).normalized;
//                 gotGaze = true;
//             }

//             // Try experimental GPU timing
//             FrameTimingManager.CaptureFrameTimings();
//             if (FrameTimingManager.GetLatestTimings(1, frameTimings) > 0)
//                 gpuExperimentalMs = (float)frameTimings[0].gpuFrameTime;
//             else
//                 gpuExperimentalMs = -1f;
//             // Calculate frame delta time
//             frameDeltaTime = Time.deltaTime * 1000f;

//             Vector3 stimVec = stimulusBall ?
//                 (stimulusBall.position - Camera.main.transform.position).normalized :
//                 Vector3.zero;

//             string gazeOriginStr = gotGaze ?
//                 $"{gazeOrigin.x:F4},{gazeOrigin.y:F4},{gazeOrigin.z:F4}" :
//                 "NaN,NaN,NaN";
//             string gazeDirStr = gotGaze ?
//                 $"{gazeDir.x:F4},{gazeDir.y:F4},{gazeDir.z:F4}" :
//                 "NaN,NaN,NaN";
//             float hcoXAngle = hcoScanner != null ? hcoScanner.GetHorizontalAngleTo(hcoScanner.xCol) : float.NaN;
//             float hcoYAngle = hcoScanner != null ? hcoScanner.GetVerticalAngleTo(hcoScanner.yCol) : float.NaN;
//             UnityEngine.Debug.Log($"XCol Angle: {hcoXAngle}, YCol Angle: {hcoYAngle}");
//             UnityEngine.Debug.Log("[DataLogger] Logging line this frame.");

//             logLines.Add($"{elapsed:F4},{cpuDt:F4},{lastGpuFrameMs:F3},{gpuExperimentalMs:F3},{frameDeltaTime:F3}," +
//                         $"{gazeOriginStr},{gazeDirStr}," +
//                         $"{hcoXAngle:F4},{hcoYAngle:F4}," +
//                         $"{stimVec.x:F4},{stimVec.y:F4},{stimVec.z:F4}," +
//                         $"{hcoCount},{buttonAPressed}"
//                         );
//             buttonAPressed = false; // Reset after logging
//             if (Time.frameCount % 30 == 0)
//                 UnityEngine.Debug.Log($"[DataLogger] Current logLines.Count = {logLines.Count}");

//         }
//         catch (System.Exception ex)
//         {
//             UnityEngine.Debug.LogError($"[DataLogger] Exception in Update: {ex.Message}");
//         }
//         // //DEBUG CODE
//         // UnityEngine.Debug.Log($"[Gaze] Valid: {eyeDevice.isValid}");

//         // if (eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazePosition, out gazeOrigin))
//         //     UnityEngine.Debug.Log($"[Gaze Origin] {gazeOrigin}");
//         // else
//         //     UnityEngine.Debug.LogWarning("[Gaze Origin] Not available");

//         // if (eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazeRotation, out gazeRot))
//         //     UnityEngine.Debug.Log($"[Gaze Rotation] {gazeRot}");
//         // else
//         //     UnityEngine.Debug.LogWarning("[Gaze Rotation] Not available");
//         // if (gotGaze)
//         // {
//         //     gazeVisualizer.position = gazeOrigin + gazeDir * 5f;
//         //     gazeVisualizer.LookAt(gazeOrigin);  // Optional
//         // }
//         // //</END DEBUG CODE>

//     }

//     void InitializeEyeDevice()
//     {
//         var devices = new List<UnityEngine.XR.InputDevice>();
//         InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.EyeTracking, devices);
//         //DEBUG CODE
//         UnityEngine.Debug.Log($"[DataLogger] EyeTracking device count: {devices.Count}");
//         foreach (var dev in devices)
//         {
//             UnityEngine.Debug.Log($"[Device] name: {dev.name}, valid: {dev.isValid}, characteristics: {dev.characteristics}");
//         }
//         //</END DEBUG CODE>
//         if (devices.Count > 0)
//         {
//             eyeDevice = devices[0];
//             eyeDeviceInitialized = true;
//             UnityEngine.Debug.Log($"[DataLogger] Eye device initialized: {eyeDevice.name}");
//         }
//         else
//         {
//             UnityEngine.Debug.LogWarning("[DataLogger] No eye tracking device found.");
//         }
//     }

//     void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras)
//     {
//         long ticks = frameTimer.ElapsedTicks;
//         lastGpuFrameMs = (float)ticks / Stopwatch.Frequency * 1000f;
//         frameTimer.Restart();
//     }

//     void OnApplicationPause(bool p) { if (p) WriteLog(); }
//     void OnApplicationQuit()
//     {
//         UnityEngine.Debug.Log("[DataLogger] OnApplicationQuit triggered. Writing logs...");
//         WriteLog();
//     }

//     void WriteLog()
//     {
//         UnityEngine.Debug.Log($"[DataLogger] Writing {logLines.Count} lines to: {logFilePath}");

//         if (logLines.Count > 1)
//         {
//             File.WriteAllLines(logFilePath, logLines);
//             UnityEngine.Debug.Log($"[DataLogger] Log saved: {logFilePath}");
//         }
//     }
//     void AddHCOs(int count)
//     {
//         for (int i = 0; i < count; i++)
//         {
//             GameObject sphere = Instantiate(
//                 hcoPrefab,
//                 hcoOrigin.position,
//                 hcoOrigin.rotation
//             );
//         }
//         hcoCount += count;
//     }
// }

// //----------------------------

// // using System.Collections.Generic;
// // using System.IO;
// // using UnityEngine;
// // using UnityEngine.XR;
// // using UnityEngine.Rendering;
// // using UnityEngine.XR.OpenXR.Features.Interactions;
// // using System.Diagnostics;

// // public class DataLogger : MonoBehaviour
// // {
// //     [Header("References")]
// //     public Transform stimulusBall;

// //     private string logFilePath;
// //     private List<string> logLines = new List<string>();
// //     private float startTime, lastFrameTime;

// //     private InputDevice eyeDevice;
// //     private bool eyeDeviceInitialized = false;

// //     // Render-based GPU frame timer
// //     private Stopwatch frameTimer = new Stopwatch();
// //     private float lastGpuFrameMs = 0f;

// //     // Experimental Unity timing
// //     private FrameTiming[] frameTimings = new FrameTiming[1];
// //     private float gpuExperimentalMs = -1f;

// //     void OnEnable()
// //     {
// //         RenderPipelineManager.endContextRendering += OnEndContextRendering;
// //         frameTimer.Start();
// //     }

// //     void OnDisable()
// //     {
// //         RenderPipelineManager.endContextRendering -= OnEndContextRendering;
// //         WriteLog();
// //     }

// //     void Start()
// //     {
// //         startTime = Time.time;
// //         lastFrameTime = Time.time;

// //         logFilePath = Path.Combine(Application.persistentDataPath, "gpu_gaze_log.csv");
// //         logLines.Add("Time(s),CPU_DeltaTime(s),GPU_FrameTime_MS,GPU_EXPERIMENTAL_MS," +
// //                      "GazeOriginX,GazeOriginY,GazeOriginZ," +
// //                      "GazeDirX,GazeDirY,GazeDirZ," +
// //                      "StimulusX,StimulusY,StimulusZ");

// //         UnityEngine.Debug.Log($"[DataLogger] Log path: {logFilePath}");
// //     }

// //     void Update()
// //     {
// //         float now = Time.time;
// //         float elapsed = now - startTime;
// //         float cpuDt = now - lastFrameTime;
// //         lastFrameTime = now;

// //         if (!eyeDeviceInitialized)
// //             InitializeEyeDevice();

// //         Vector3 gazeOrigin = Vector3.zero;
// //         Vector3 gazeDir = Vector3.zero;
// //         bool gotGaze = false;

// //         if (eyeDeviceInitialized &&
// //             eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazePosition, out gazeOrigin) &&
// //             eyeDevice.TryGetFeatureValue(EyeTrackingUsages.gazeRotation, out Quaternion gazeRot))
// //         {
// //             gazeDir = (gazeRot * Vector3.forward).normalized;
// //             gotGaze = true;
// //         }

// //         // Try experimental GPU timing
// //         FrameTimingManager.CaptureFrameTimings();
// //         if (FrameTimingManager.GetLatestTimings(1, frameTimings) > 0)
// //             gpuExperimentalMs = (float)frameTimings[0].gpuFrameTime;
// //         else
// //             gpuExperimentalMs = -1f;

// //         Vector3 stimVec = stimulusBall ?
// //             (stimulusBall.position - Camera.main.transform.position).normalized :
// //             Vector3.zero;

// //         string gazeOriginStr = gotGaze ?
// //             $"{gazeOrigin.x:F4},{gazeOrigin.y:F4},{gazeOrigin.z:F4}" :
// //             "NaN,NaN,NaN";
// //         string gazeDirStr = gotGaze ?
// //             $"{gazeDir.x:F4},{gazeDir.y:F4},{gazeDir.z:F4}" :
// //             "NaN,NaN,NaN";

// //         logLines.Add($"{elapsed:F4},{cpuDt:F4},{lastGpuFrameMs:F3},{gpuExperimentalMs:F3}," +
// //                      $"{gazeOriginStr},{gazeDirStr}," +
// //                      $"{stimVec.x:F4},{stimVec.y:F4},{stimVec.z:F4}");
// //     }

// //     void InitializeEyeDevice()
// //     {
// //         var devices = new List<InputDevice>();
// //         InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.EyeTracking, devices);
// //         if (devices.Count > 0)
// //         {
// //             eyeDevice = devices[0];
// //             eyeDeviceInitialized = true;
// //             UnityEngine.Debug.Log($"[DataLogger] Eye device: {eyeDevice.name}");
// //         }
// //         else
// //         {
// //             UnityEngine.Debug.LogWarning("[DataLogger] No eye tracking device found.");
// //         }
// //     }

// //     void OnEndContextRendering(ScriptableRenderContext context, List<Camera> cameras)
// //     {
// //         long ticks = frameTimer.ElapsedTicks;
// //         lastGpuFrameMs = (float)ticks / Stopwatch.Frequency * 1000f;
// //         frameTimer.Restart();
// //     }

// //     void OnApplicationPause(bool p) { if (p) WriteLog(); }
// //     void OnApplicationQuit() { WriteLog(); }

// //     void WriteLog()
// //     {
// //         if (logLines.Count > 1)
// //         {
// //             File.WriteAllLines(logFilePath, logLines);
// //             UnityEngine.Debug.Log($"[DataLogger] Log saved: {logFilePath}");
// //         }
// //     }
// // }

