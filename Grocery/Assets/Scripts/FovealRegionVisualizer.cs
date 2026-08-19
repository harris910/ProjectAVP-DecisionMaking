using UnityEngine;
using UnityEngine.XR;

public class FoveationDebugger : MonoBehaviour
{
    void Update()
    {
        var xrDisplay = GetDisplaySubsystem();
        if (xrDisplay != null)
        {
            // Check if foveation is even active
            float level = xrDisplay.foveatedRenderingLevel;
            
            // Check if Gaze (Dynamic) is allowed/active
            // Note: FoveatedRenderingFlags.GazeAllowed is the key for DFR
            var flags = xrDisplay.foveatedRenderingFlags;

            Debug.Log($"Foveation Level: {level} | Flags: {flags}");
        }
    }

    XRDisplaySubsystem GetDisplaySubsystem()
    {
        System.Collections.Generic.List<XRDisplaySubsystem> displays = new();
        SubsystemManager.GetSubsystems(displays);
        return displays.Count > 0 ? displays[0] : null;
    }
}