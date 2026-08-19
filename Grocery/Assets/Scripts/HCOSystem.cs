using UnityEngine;
using System.Collections.Generic;

public class HCOSystem : MonoBehaviour
{
    [Header("HCO Grid Configuration")]
    public int gridRows = 2;
    public int gridColumns = 2;
    public float gridDistance = 2.0f;
    public float cellSize = 0.5f;
    public float cellSpacingX = 1.5f;
    public float cellSpacingY = 1.5f;
   
    [Header("Triangle Count Configuration")]
    public int[] triangleCounts = new int[] { 27000,27000,27000,27000};
   
    [Header("Materials")]
    public Material[] hcoMaterials;
    public bool useMaterials = true;
   
    [Header("References")]
    public Camera targetCamera;
   
    private List<GameObject> hcoObjects = new List<GameObject>();
   
    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;
           
        CreateHCOGrid();
    }
   
    void CreateHCOGrid()
    {
        int hcoIndex = 0;
       
        // Calculate total width and height including spacing
        float totalWidth = gridColumns * cellSize + (gridColumns - 1) * cellSpacingX;
        float totalHeight = gridRows * cellSize + (gridRows - 1) * cellSpacingY;
       
        Vector3 startPos = new Vector3(-totalWidth / 2, -totalHeight / 2, gridDistance);
       
        for (int row = 0; row < gridRows; row++)
        {
            for (int col = 0; col < gridColumns; col++)
            {
                GameObject hco = new GameObject($"HCO_{row}_{col}");
                hco.transform.SetParent(transform);
               
                // Position with spacing
                Vector3 localPos = startPos + new Vector3(
                    col * (cellSize + cellSpacingX) + cellSize / 2,
                    row * (cellSize + cellSpacingY) + cellSize / 2,
                    0
                );
                hco.transform.localPosition = localPos;
                hco.transform.localScale = Vector3.one * cellSize;
                hco.layer = LayerMask.NameToLayer("HCO_Debug");
               
                // Add mesh components
                MeshFilter meshFilter = hco.AddComponent<MeshFilter>();
                MeshRenderer meshRenderer = hco.AddComponent<MeshRenderer>();
               
                // Generate high-poly mesh
                int triangleCount = triangleCounts[hcoIndex % triangleCounts.Length];
                meshFilter.mesh = GenerateHighPolyMesh(triangleCount);
               
                // Assign material
                if (useMaterials && hcoMaterials != null && hcoMaterials.Length > 0)
                {
                    meshRenderer.material = hcoMaterials[hcoIndex % hcoMaterials.Length];
                }
                else
                {
                    Material mat = new Material(Shader.Find("Standard"));
                    mat.SetFloat("_Mode", 3);
                    mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                    mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    mat.SetInt("_ZWrite", 0);
                    mat.DisableKeyword("_ALPHATEST_ON");
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                    mat.renderQueue = 3000;
                    mat.color = new Color(1, 1, 1, 1);
                    meshRenderer.material = mat;
                }
               
                meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                meshRenderer.receiveShadows = false;
                meshRenderer.allowOcclusionWhenDynamic = false;
               
                // Add visibility monitor component
                //hco.AddComponent<HCOVisibilityMonitor>();
               
                hcoObjects.Add(hco);
               
                Debug.Log($"Created HCO_{row}_{col} with {triangleCount} triangles at position {localPos}");
                hcoIndex++;
            }
        }
    }
   
    Mesh GenerateHighPolyMesh(int targetTriangles)
    {
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
       
        int subdivPerSide = Mathf.CeilToInt(Mathf.Sqrt(targetTriangles / 2));
        int vertCount = (subdivPerSide + 1) * (subdivPerSide + 1);
        Vector3[] vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
       
        float step = 1.0f / subdivPerSide;
        int index = 0;
       
        for (int y = 0; y <= subdivPerSide; y++)
        {
            for (int x = 0; x <= subdivPerSide; x++)
            {
                vertices[index] = new Vector3((x * step - 0.5f), (y * step - 0.5f), 0);
                uvs[index] = new Vector2(x * step, y * step);
                index++;
            }
        }
       
        int[] triangles = new int[subdivPerSide * subdivPerSide * 6];
        int triIndex = 0;
       
        for (int y = 0; y < subdivPerSide; y++)
        {
            for (int x = 0; x < subdivPerSide; x++)
            {
                int bottomLeft = y * (subdivPerSide + 1) + x;
                int bottomRight = bottomLeft + 1;
                int topLeft = bottomLeft + (subdivPerSide + 1);
                int topRight = topLeft + 1;
               
                triangles[triIndex++] = bottomLeft;
                triangles[triIndex++] = topLeft;
                triangles[triIndex++] = bottomRight;
               
                triangles[triIndex++] = bottomRight;
                triangles[triIndex++] = topLeft;
                triangles[triIndex++] = topRight;
            }
        }
       
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        //mesh.OptimizeReorderVertexBuffer();
       
        return mesh;
    }
   
    void LateUpdate()
    {
        if (targetCamera != null)
        {
            transform.position = targetCamera.transform.position;
            transform.rotation = targetCamera.transform.rotation;
        }
    }
   
    public GameObject GetHCOAtScreenPosition(Vector2 screenPos)
    {
        int col = Mathf.Clamp(Mathf.FloorToInt((screenPos.x / Screen.width) * gridColumns), 0, gridColumns - 1);
        int row = Mathf.Clamp(Mathf.FloorToInt((screenPos.y / Screen.height) * gridRows), 0, gridRows - 1);
        int index = row * gridColumns + col;
       
        return (index >= 0 && index < hcoObjects.Count) ? hcoObjects[index] : null;
    }
   
    // Get total number of HCOs
    public int GetHCOCount()
    {
        return hcoObjects.Count;
    }
   
    // Get HCO by index
    public GameObject GetHCOByIndex(int index)
    {
        if (index >= 0 && index < hcoObjects.Count)
            return hcoObjects[index];
        return null;
    }
   
    // Check if HCO is fully visible (rendered) by checking actual GPU rendering
    // Returns 1 if actually rendered by GPU, 0 if culled
    // Uses OnBecameVisible/OnBecameInvisible callbacks which are THE MOST RELIABLE
    // public int IsHCORenderedCompletely(int index, Camera cam)
    // {
    //     if (cam == null || index < 0 || index >= hcoObjects.Count)
    //         return 0;
       
    //     GameObject hco = hcoObjects[index];
    //     //HCOVisibilityMonitor monitor = hco.GetComponent<HCOVisibilityMonitor>();
       
    //     if (monitor == null)
    //         return 0;
       
    //     // Return 1 if actually visible to GPU, 0 if culled
    //     return monitor.isActuallyVisible ? 1 : 0;
    // }
   
    // Get the screen pixel area that the HCO mesh covers
    // This uses the same method as shown in your image
    // public float GetHCOScreenPixelArea(int index, Camera cam)
    // {
    //     if (cam == null || index < 0 || index >= hcoObjects.Count)
    //         return 0f;
       
    //     GameObject hco = hcoObjects[index];
    //     return GetScreenPixelArea(hco, cam);
    // }
   
    // Helper method that calculates actual screen pixel area
    // Matches the implementation from your image
    // private float GetScreenPixelArea(GameObject obj, Camera cam)
    // {
    //     Renderer r = obj.GetComponent<Renderer>();
    //     if (r == null)
    //         return 0f;
       
    //     Bounds b = r.bounds;
       
    //     Vector3 p1 = cam.WorldToScreenPoint(b.min);
    //     Vector3 p2 = cam.WorldToScreenPoint(b.max);
       
    //     float width = Mathf.Abs(p2.x - p1.x);
    //     float height = Mathf.Abs(p2.y - p1.y);
       
    //     return width * height; // pixel area
    // }
}
