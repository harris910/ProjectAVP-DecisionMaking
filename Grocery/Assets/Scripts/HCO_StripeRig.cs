using System.Collections.Generic;
using UnityEngine;

public class HCO_StripeRig : MonoBehaviour
{
    [Header("Refs")]
    public Camera mainCam;                  // defaults to Camera.main
    public Transform xGroup;                // optional; script will create if null
    public Transform yGroup;                // optional
    public Material invisibleHeavy;         // required
    public string hcoLayerName = "HCO";     // must exist
    public MonoBehaviour masterVariables;   // optional reference to your MasterVariables

    [Header("Plane Alignment")]
    public float planeZ = 4.0f;             // meters in front of camera
    public bool followRotation = true;

    [Header("Stripe Geometry (meters)")]
    public Vector2 stripeSize = new(1.0f, 6.0f); // width x height
    public float stripeGap = 0.25f;
    public int stripeCount = 1;

    public enum Axis { X, Y }

    [Header("Scanning")]
    public Axis activeAxis = Axis.X;
    public float span = 6.0f;              // travel distance in meters
    public float speed = 1.0f;             // m/s across span
    public float dwellAtEnds = 0.2f;       // seconds
    public bool alternateAxes = true;      // X then Y, repeat

    [Header("Shader Knobs")]
    public float workIters = 256f;         // _WorkIters
    public int stereoMask = 2;             // 2 = both eyes; 0=L,1=R
    public bool debugVisible = false;      // toggles faint orange in material

    [Header("Runtime (readonly)")]
    [Range(0, 1)] public float u01;         // 0..1 sweep param
    public bool movingForward = true;

    readonly List<Transform> xStripes = new();
    readonly List<Transform> yStripes = new();

    float tLast, dwellTimer = 0f;
    int hcoLayer = -1;

    void Start()
    {
        if (!mainCam) mainCam = Camera.main;
        if (!invisibleHeavy) { Debug.LogError("[HCO_StripeRig] InvisibleHeavy material missing."); enabled = false; return; }

        // Optional: pull defaults from MasterVariables if provided
        TryInheritFromMaster();

        hcoLayer = LayerMask.NameToLayer(hcoLayerName);
        if (hcoLayer < 0) { Debug.LogError($"[HCO_StripeRig] Layer '{hcoLayerName}' not found."); enabled = false; return; }

        if (!xGroup) { xGroup = new GameObject("Xrects").transform; xGroup.SetParent(transform, false); }
        if (!yGroup) { yGroup = new GameObject("Yrects").transform; yGroup.SetParent(transform, false); }

        BuildGroup(xGroup, xStripes);
        BuildGroup(yGroup, yStripes);

        ApplyShaderParams();
        PositionRigOnPlane();
        tLast = Time.time;
    }

    void Update()
    {
        ApplyShaderParams();
        PositionRigOnPlane();

        float now = Time.time;
        float dt = now - tLast; tLast = now;
        StepScan(dt);
    }

    void ApplyShaderParams()
    {
        if (invisibleHeavy.HasFloat("_WorkIters")) invisibleHeavy.SetFloat("_WorkIters", workIters);
        if (invisibleHeavy.HasInt("_StereoMask")) invisibleHeavy.SetInt("_StereoMask", stereoMask);
        if (invisibleHeavy.HasFloat("_DebugVisible")) invisibleHeavy.SetFloat("_DebugVisible", debugVisible ? 1f : 0f);
    }

    void PositionRigOnPlane()
    {
        var camT = mainCam.transform;
        transform.position = camT.TransformPoint(0, 0, planeZ);
        if (followRotation) transform.rotation = camT.rotation;
    }

    void StepScan(float dt)
    {
        if (dwellTimer > 0f) { dwellTimer -= dt; return; }

        float distance = Mathf.Max(0.0001f, span);
        float dir = movingForward ? 1f : -1f;
        float du = (speed / distance) * dt * dir;
        u01 = Mathf.Clamp01(u01 + du);

        if (u01 >= 1f || u01 <= 0f)
        {
            movingForward = !movingForward;
            dwellTimer = dwellAtEnds;
            if (alternateAxes && (u01 <= 0f || u01 >= 1f))
                activeAxis = (activeAxis == Axis.X) ? Axis.Y : Axis.X;
        }

        // move whichever group is active; park the other at start edge
        MoveGroup(xStripes, Axis.X, activeAxis == Axis.X ? u01 : 0f);
        MoveGroup(yStripes, Axis.Y, activeAxis == Axis.Y ? u01 : 0f);
    }

    void BuildGroup(Transform parent, List<Transform> store)
    {
        for (int i = parent.childCount - 1; i >= 0; --i) Destroy(parent.GetChild(i).gameObject);
        store.Clear();

        float total = stripeCount * stripeSize.x + (stripeCount - 1) * stripeGap;
        float x0 = -0.5f * total + 0.5f * stripeSize.x;

        for (int i = 0; i < stripeCount; i++)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = $"{parent.name}_Stripe_{i}";
            go.layer = hcoLayer;

            var t = go.transform;
            t.SetParent(parent, false);
            t.localRotation = Quaternion.identity;
            t.localScale = new Vector3(stripeSize.x, stripeSize.y, 1f);
            t.localPosition = new Vector3(x0 + i * (stripeSize.x + stripeGap), 0f, 0f);

            var mr = go.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; // turn On if you explicitly want shadow cost
            mr.receiveShadows = false;
            mr.sharedMaterial = invisibleHeavy;

            store.Add(t);
        }
    }

    void MoveGroup(List<Transform> stripes, Axis axis, float u)
    {
        float half = span * 0.5f;
        float offset = Mathf.Lerp(-half, +half, u);
        Vector3 baseOffset = axis == Axis.X ? new Vector3(offset, 0f, 0f)
                                            : new Vector3(0f, offset, 0f);

        foreach (var s in stripes)
        {
            var lp = s.localPosition;
            s.localPosition = new Vector3(lp.x, lp.y, 0f) + baseOffset;
        }
    }

    public IEnumerable<Transform> ActiveStripes()
        => (activeAxis == Axis.X) ? xStripes : yStripes;

    public (float azDeg, float elDeg) AzElTo(Transform t)
    {
        var cam = mainCam.transform;
        var dir = (t.position - cam.position).normalized;
        float az = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        float el = Mathf.Asin(dir.y) * Mathf.Rad2Deg;
        return (az, el);
    }

    void TryInheritFromMaster()
    {
        if (!masterVariables) return;
        var mv = masterVariables;
        System.Type typ = mv.GetType();
        void Pull<T>(string name, System.Action<T> apply)
        {
            var f = typ.GetField(name);
            if (f != null && f.FieldType == typeof(T))
                apply((T)f.GetValue(mv));
        }

        Pull("hcoPlaneZ", (float v) => planeZ = v);
        Pull("hcoSpan", (float v) => span = v);
        Pull("hcoSpeed", (float v) => speed = v);
        Pull("hcoStripeCount", (int v) => stripeCount = v);
        Pull("hcoStripeWidth", (float v) => stripeSize.x = v);
        Pull("hcoStripeHeight", (float v) => stripeSize.y = v);
        Pull("hcoStripeGap", (float v) => stripeGap = v);
        Pull("hcoWorkIters", (float v) => workIters = v);
        Pull("hcoAlternateAxes", (bool v) => alternateAxes = v);
    }
}
