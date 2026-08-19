using UnityEngine;
using UnityEngine.Rendering;
using System.Collections;

public class CameraRenderTimer : MonoBehaviour
{
    public static float lastRenderDurationMs = -1f;
    private float renderStartTime;

    void OnEnable()
    {
        UnityEngine.Debug.Log("[RenderTimer] Subscribing to RenderPipelineManager events.");
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
    }

    private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera != Camera.main) return;

        UnityEngine.Debug.Log("[RenderTimer] OnBeginCameraRendering triggered.");
        renderStartTime = Time.realtimeSinceStartup;

        // Start timing until end-of-frame
        StartCoroutine(MeasureRenderTime());

    }

    private IEnumerator MeasureRenderTime()
    {
        yield return new WaitForEndOfFrame();
        float renderEndTime = Time.realtimeSinceStartup;
        lastRenderDurationMs = (renderEndTime - renderStartTime) * 1000f;
        UnityEngine.Debug.Log($"[RenderTimer] Frame render took {lastRenderDurationMs:F3} ms");
    }
}
