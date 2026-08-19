using UnityEngine;

public class MasterVariables : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 2.0f;

    [Header("Data Logging Settings")]
    public bool enableLogging = true;

    [Header("Experiment Controls")]
    public bool autoStartExperiment = true;
    public float experimentDuration = 60f;
    public float hcoPlaneZ = 4f;
    public float hcoSpan = 6f;
    public float hcoSpeed = 1f;
    public int hcoStripeCount = 1;
    public float hcoStripeWidth = 1f;
    public float hcoStripeHeight = 6f;
    public float hcoStripeGap = 0.25f;
    public float hcoWorkIters = 256f;
    public bool hcoAlternateAxes = true;

    //Debug
    public void PrintConfig()
    {
        Debug.Log($"[MasterVariables] Walk Speed: {walkSpeed}, Logging Enabled: {enableLogging}, Duration: {experimentDuration}s");
    }
}
