// Assets/Scripts/HCO_Logger.cs
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

public class HCO_Logger : MonoBehaviour
{
    [Header("Refs")]
    public HCO_StripeRig rig;
    public Camera mainCam;

    [Header("File")]
    public string fileName = "gpu_gaze_log.csv";

    string path;
    float t0, tLast;
    readonly List<string> lines = new();
    FrameTiming[] ft = new FrameTiming[1];

    // Eye tracking cache
    List<InputDevice> _eyeDevices = new();
    static readonly InputFeatureUsage<Vector3> EyeGazePosition = new("eyeGazePosition");
    static readonly InputFeatureUsage<Quaternion> EyeGazeRotation = new("eyeGazeRotation");

    bool TryGetRawOrFixation(out Vector3 origin, out Vector3 dir)
    {
        origin = default; dir = default;

        // Query devices that claim eye-tracking capability
        List<InputDevice> eyes = new();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.EyeTracking, eyes);
        foreach (var d in eyes)
        {
            // 1) Preferred: raw combined gaze pose (OpenXR eye-gaze interaction)
            if (d.TryGetFeatureValue(EyeGazePosition, out Vector3 o) &&
                d.TryGetFeatureValue(EyeGazeRotation, out Quaternion r))
            {
                origin = o;
                dir = (r * Vector3.forward).normalized;
                return true;
            }

            // 2) Fallback: fixation point from Eyes struct
            if (d.TryGetFeatureValue(CommonUsages.eyesData, out Eyes e) &&
                e.TryGetFixationPoint(out Vector3 fixation))
            {
                // Use the HMD/camera as the nominal origin and point toward fixation
                var cam = mainCam ? mainCam.transform : null;
                origin = cam ? cam.position : Vector3.zero;
                dir = (fixation - origin).normalized;
                return true;
            }
        }
        return false; // neither available
    }
    void Start()
    {
        if (!mainCam) mainCam = Camera.main;
        if (!rig) rig = FindAnyObjectByType<HCO_StripeRig>();

        path = Path.Combine(Application.persistentDataPath, fileName);
        t0 = tLast = Time.time;

        lines.Add("t,dt_ms,render_ms,gpu_ms,axis,u01,stereoMask,workIters," +
                  "stripeIdx,az_deg,el_deg,hco_x,hco_y,hco_z," +
                  "GazeOriginX,GazeOriginY,GazeOriginZ,GazeDirX,GazeDirY,GazeDirZ");

        Debug.Log($"[HCO_Logger] Writing to: {path}");
    }

    void Update()
    {
        if (!rig || !mainCam) return;

        float now = Time.time;
        float dt = now - tLast; tLast = now;
        float elapsed = now - t0;

        // timings
        FrameTimingManager.CaptureFrameTimings();
        double gpuMs = -1.0;
        if (FrameTimingManager.GetLatestTimings(1, ft) > 0) gpuMs = ft[0].gpuFrameTime;

        float renderMs = CameraRenderTimer.lastRenderDurationMs; // your existing script

        // eye gaze (OpenXR via InputDevices; may or may not be present)
        Vector3 gazeOrigin, gazeDir;
        bool hasGaze = TryGetRawOrFixation(out gazeOrigin, out gazeDir);

        var axis = rig.activeAxis.ToString();
        int stereoMask = rig.stereoMask;
        float work = rig.workIters;
        float u01 = rig.u01;

        int idx = 0;
        foreach (var t in rig.ActiveStripes())
        {
            var (az, el) = rig.AzElTo(t);
            var p = t.position;

            lines.Add(string.Format(
                CultureInfo.InvariantCulture,
                "{0:F6},{1:F3},{2:F3},{3:F3},{4},{5:F3},{6},{7:F0},{8},{9:F3},{10:F3},{11:F3},{12:F3},{13:F3},{14:F3},{15:F3},{16:F3},{17:F3},{18:F3}",
                elapsed, dt * 1000f, renderMs, gpuMs,
                axis, u01, stereoMask, work,
                idx++, az, el, p.x, p.y, p.z,
                hasGaze ? gazeOrigin.x : float.NaN,
                hasGaze ? gazeOrigin.y : float.NaN,
                hasGaze ? gazeOrigin.z : float.NaN,
                hasGaze ? gazeDir.x : float.NaN,
                hasGaze ? gazeDir.y : float.NaN,
                hasGaze ? gazeDir.z : float.NaN
            ));
        }

        if (Time.frameCount % 120 == 0) Flush();
    }

    void OnApplicationPause(bool p) { if (p) Flush(); }
    void OnApplicationQuit() { Flush(); }

    void Flush()
    {
        if (lines.Count > 1) File.WriteAllLines(path, lines);
    }

    
}
