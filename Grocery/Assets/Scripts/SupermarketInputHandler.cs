using UnityEngine;
using Unity.PolySpatial.InputDevices;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.LowLevel;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class SupermarketInputHandler : MonoBehaviour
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
                var enterButton = pinched.GetComponent<EnterSupermarketSelector>();
                if (enterButton != null)
                    enterButton.OnDirectPinchSelect();
            }
        }
    }
}