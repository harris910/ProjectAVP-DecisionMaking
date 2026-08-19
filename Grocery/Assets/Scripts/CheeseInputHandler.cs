// using UnityEngine;
// using Unity.PolySpatial.InputDevices;
// using UnityEngine.InputSystem.EnhancedTouch;
// using UnityEngine.InputSystem.LowLevel;
// using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
// using TouchPhase = UnityEngine.InputSystem.TouchPhase;

// public class CheeseInputHandler : MonoBehaviour
// {
//     private GameObject lastGazedObject;

//     void OnEnable()
//     {
//         EnhancedTouchSupport.Enable();
//     }

//     void Update()
//     {
//         // --- Gaze Hover ---
//         Ray ray = new Ray(Camera.main.transform.position,
//                           Camera.main.transform.forward);
//         RaycastHit hit;

//         if (Physics.Raycast(ray, out hit, 20f))
//         {
//             GameObject gazed = hit.collider.gameObject;

//             if (gazed != lastGazedObject)
//             {
//                 if (lastGazedObject != null)
//                 {
//                     var prev = lastGazedObject.GetComponent<CheeseOptionSelector>();
//                     if (prev != null) prev.OnGazeExit();
//                 }

//                 var curr = gazed.GetComponent<CheeseOptionSelector>();
//                 if (curr != null)
//                 {
//                     curr.OnGazeEnter();
//                     Debug.Log("Gazing at: " + curr.cheeseName);
//                 }

//                 lastGazedObject = gazed;
//             }
//         }
//         else
//         {
//             if (lastGazedObject != null)
//             {
//                 var prev = lastGazedObject.GetComponent<CheeseOptionSelector>();
//                 if (prev != null) prev.OnGazeExit();
//                 lastGazedObject = null;
//             }
//         }

//         // --- Pinch Selection ---
//         var activeTouches = Touch.activeTouches;

//         if (activeTouches.Count > 0)
//         {
//             SpatialPointerState touchData = EnhancedSpatialPointerSupport
//                 .GetPointerState(activeTouches[0]);

//             if (touchData.Kind == SpatialPointerKind.IndirectPinch &&
//                 activeTouches[0].phase == TouchPhase.Began)
//             {
//                 GameObject pinched = touchData.targetObject;
//                 if (pinched != null)
//                 {
//                     var selector = pinched.GetComponent<CheeseOptionSelector>();
//                     if (selector != null)
//                         selector.OnDirectPinchSelect();
//                 }
//             }
//         }
//     }
// }





using UnityEngine;
using Unity.PolySpatial.InputDevices;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class CheeseInputHandler : MonoBehaviour
{
    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        var activeTouches = Touch.activeTouches;
        if (activeTouches.Count == 0) return;

        SpatialPointerState touchData = EnhancedSpatialPointerSupport
            .GetPointerState(activeTouches[0]);

        if (touchData.Kind == SpatialPointerKind.IndirectPinch &&
            activeTouches[0].phase == TouchPhase.Began)
        {
            GameObject pinched = touchData.targetObject;
            if (pinched != null)
            {
                var selector = pinched.GetComponent<CheeseOptionSelector>();
                if (selector != null)
                    selector.OnDirectPinchSelect();
                
                var arrow = pinched.GetComponent<ArrowSelector>();
                if (arrow != null)
                    arrow.OnDirectPinchSelect();
            }
        }
    }
}