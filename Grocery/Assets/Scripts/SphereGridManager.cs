// using UnityEngine;

// public class SphereGridManager : MonoBehaviour
// {
//     [Header("Grid Settings")]
//     public float distance = 1.2f;          // Distance in front of camera (closer)
//     public float horizontalSpacing = 0.3f; // Left-right spacing (smaller for closer view)
//     public float verticalSpacing = 0f;   // Up-down spacing (smaller for closer view)

//     [Header("Sphere Prefab")]
//     public GameObject spherePrefab;        // Drag your sphere prefab here

//     [Header("Overlapping Spheres")]
//     public int startingSpheres = 10;       // First point gets 10 spheres
//     public int increment = 10;             // Each subsequent point gets 10 more
//     public float overlapOffset = 0.001f;   // Small offset to create overlapping effect

//     [Header("Or Use Existing Spheres")]
//     public Transform spheresParent;        // Drag the parent containing existing spheres

//     private Transform camTransform;
//     private Transform[][] spheres = new Transform[6][]; // 6 grid points, each with different number of spheres
//     private GameObject container;
//     private int[] spheresPerPoint = new int[6];  // Track how many spheres each point has

//     // 2x3 grid layout (relative to head) - 6 spheres total
//     private readonly Vector2[] gridOffsets = new Vector2[6]
//     {
//         new Vector2(-1,  1), new Vector2(0,  1), new Vector2(1,  1),  // Top row
//         new Vector2(-1, -1), new Vector2(0, -1), new Vector2(1, -1)   // Bottom row
//     };

//     void Start()
//     {
//         // Try multiple methods to find camera (Quest compatibility)
//         camTransform = Camera.main?.transform;
        
//         if (camTransform == null)
//         {
//             GameObject centerEye = GameObject.Find("CenterEyeAnchor");
//             if (centerEye != null)
//                 camTransform = centerEye.transform;
//         }
        
//         if (camTransform == null)
//         {
//             Debug.LogError("❌ No Main Camera found!");
//             enabled = false;
//             return;
//         }

//         Debug.Log($"✅ Using camera: {camTransform.name}");
//         SetupSpheres();
//     }

//     void SetupSpheres()
//     {
//         // Calculate how many spheres each point should have
//         // Point 0: 10, Point 1: 20, Point 2: 30, Point 3: 40, Point 4: 50, Point 5: 60
//         int totalSpheres = 0;
//         for (int i = 0; i < 6; i++)
//         {
//             spheresPerPoint[i] = startingSpheres + (i * increment);
//             totalSpheres += spheresPerPoint[i];
//         }

//         Debug.Log($"📊 Sphere distribution: {string.Join(", ", spheresPerPoint)}");
//         Debug.Log($"📊 Total spheres to create: {totalSpheres}");

//         // Initialize the jagged array with variable sizes
//         for (int i = 0; i < 6; i++)
//         {
//             spheres[i] = new Transform[spheresPerPoint[i]];
//         }

//         // Option 1: Use existing spheres from parent
//         if (spheresParent != null && spheresParent.childCount >= totalSpheres)
//         {
//             // Create a container and parent it to camera
//             container = new GameObject("SpheresGrid");
//             container.transform.SetParent(camTransform);
//             container.transform.localPosition = Vector3.zero;
//             container.transform.localRotation = Quaternion.identity;
            
//             int childIndex = 0;
//             for (int i = 0; i < 6; i++)
//             {
//                 for (int j = 0; j < spheresPerPoint[i]; j++)
//                 {
//                     spheres[i][j] = spheresParent.GetChild(childIndex);
//                     childIndex++;
                    
//                     // Reparent to container
//                     spheres[i][j].SetParent(container.transform);
                    
//                     // Set local position with slight offset for overlapping
//                     Vector3 basePosition = ComputeLocalOffset(gridOffsets[i]);
//                     Vector3 offset = new Vector3(0, 0, j * overlapOffset);
//                     spheres[i][j].localPosition = basePosition + offset;
//                     spheres[i][j].localRotation = Quaternion.identity;
                    
//                     // Make spheres render on top
//                     Renderer renderer = spheres[i][j].GetComponent<Renderer>();
//                     if (renderer != null)
//                     {
//                         renderer.material.renderQueue = 5000 + j;
//                         renderer.material.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
//                     }
//                 }
//             }
//             Debug.Log($"✅ Using existing {totalSpheres} spheres from parent");
//         }
//         // Option 2: Create new spheres from prefab
//         else if (spherePrefab != null)
//         {
//             // Create container and PARENT it to camera
//             container = new GameObject("SpheresGrid");
//             container.transform.SetParent(camTransform);
//             container.transform.localPosition = Vector3.zero;
//             container.transform.localRotation = Quaternion.identity;

//             for (int i = 0; i < 6; i++)
//             {
//                 // Create a sub-container for each grid point
//                 GameObject pointContainer = new GameObject($"Point_{i + 1}_({spheresPerPoint[i]}spheres)");
//                 pointContainer.transform.SetParent(container.transform);
//                 pointContainer.transform.localPosition = ComputeLocalOffset(gridOffsets[i]);
//                 pointContainer.transform.localRotation = Quaternion.identity;

//                 // Create multiple overlapping spheres at this point
//                 for (int j = 0; j < spheresPerPoint[i]; j++)
//                 {
//                     GameObject sphere = Instantiate(spherePrefab, pointContainer.transform);
//                     sphere.name = $"Sphere_{i + 1}_{j + 1}";
//                     spheres[i][j] = sphere.transform;
                    
//                     // Set local position with slight offset for overlapping
//                     Vector3 offset = new Vector3(0, 0, j * overlapOffset);
//                     spheres[i][j].localPosition = offset;
//                     spheres[i][j].localRotation = Quaternion.identity;
                    
//                     // Make spheres render on top with different render queue for each layer
//                     Renderer renderer = sphere.GetComponent<Renderer>();
//                     if (renderer != null)
//                     {
//                         renderer.material.renderQueue = 5000 + j;
//                         renderer.material.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
//                     }
//                 }
//             }
//             Debug.Log($"✅ Created {totalSpheres} spheres with incremental distribution");
//         }
//         else
//         {
//             Debug.LogError("❌ Please assign either spheresParent or spherePrefab!");
//             enabled = false;
//         }
//     }

//     private Vector3 ComputeLocalOffset(Vector2 offset)
//     {
//         // X = horizontal, Y = vertical, Z = distance forward
//         return new Vector3(
//             offset.x * horizontalSpacing, 
//             offset.y * verticalSpacing, 
//             distance
//         );
//     }

//     // Get sphere at specific grid point and layer
//     public Transform GetSphere(int gridPoint, int layer)
//     {
//         if (gridPoint >= 0 && gridPoint < 6 && layer >= 0 && layer < spheresPerPoint[gridPoint])
//         {
//             return spheres[gridPoint][layer];
//         }
//         return null;
//     }

//     // Get how many spheres a specific grid point has
//     public int GetSphereCount(int gridPoint)
//     {
//         if (gridPoint >= 0 && gridPoint < 6)
//         {
//             return spheresPerPoint[gridPoint];
//         }
//         return 0;
//     }

//     // Visualize the grid in editor
//     void OnDrawGizmos()
//     {
//         if (!Application.isPlaying || camTransform == null) return;

//         Gizmos.color = Color.cyan;
//         for (int i = 0; i < gridOffsets.Length; i++)
//         {
//             Vector3 localOffset = ComputeLocalOffset(gridOffsets[i]);
//             Vector3 worldPos = camTransform.TransformPoint(localOffset);
//             Gizmos.DrawWireSphere(worldPos, 0.05f);
            
//             // Draw additional gizmos for overlapping spheres
//             int count = (spheresPerPoint != null && spheresPerPoint.Length > i) ? spheresPerPoint[i] : startingSpheres + (i * increment);
//             Gizmos.color = Color.yellow;
//             for (int j = 1; j < count; j++)
//             {
//                 Vector3 offsetPos = worldPos + camTransform.forward * (j * overlapOffset);
//                 Gizmos.DrawWireSphere(offsetPos, 0.048f);
//             }
//             Gizmos.color = Color.cyan;
//         }
//     }
// }


