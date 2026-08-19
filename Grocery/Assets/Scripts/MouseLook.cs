using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.XR;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody; // Should be Camera Offset
    public Transform mainCamera; // Should be Main Camera
    public float sensitivity = 100f;

    private bool cursorLocked = true;
    private bool isXRActive = false;
    private float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // XR check using XRDisplaySubsystem
        List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
        SubsystemManager.GetSubsystems(displays);
        foreach (var display in displays)
        {
            if (display.running)
            {
                isXRActive = true;
                break;
            }
        }
    }

    void Update()
    {
        
        // Toggle cursor lock with Escape key
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            cursorLocked = !cursorLocked;
            Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !cursorLocked;
        }

        if (!cursorLocked)
            return;

        // Mouse look logic
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * sensitivity * Time.deltaTime;
        float mouseY = mouseDelta.y * sensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        mainCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}


// using System.Collections;
// using System.Collections.Generic;  // For List<>
// using UnityEngine;
// using UnityEngine.InputSystem;     // For Input System
// using UnityEngine.XR;             // For XRDisplaySubsystem
// using UnityEngine.XR.Management;  // For XR General Settings


// public class MouseLook : MonoBehaviour
// {
//     public Transform playerBody;
//     public Transform mainCamera;
//     public float sensitivity = 100f;
//     public InputAction lookInputAction;

//     private float xRotation = 0f;
//     private bool cursorLocked = true; // <-- Add this here!

//     void OnEnable()
//     {
//         lookInputAction.Enable();
//     }

//     void OnDisable()
//     {
//         lookInputAction.Disable();
//     }

//     void Update()
//     {
//         if (IsHeadsetPresent())
//         {
//             // Skip mouse look when in VR.
//             return;
//         }

//         if (Keyboard.current.escapeKey.wasPressedThisFrame)
//         {
//             cursorLocked = !cursorLocked;
//             Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
//             Cursor.visible = !cursorLocked;
//         }

//         if (!cursorLocked) return;

//         Vector2 mouseInput = lookInputAction.ReadValue<Vector2>() * sensitivity * Time.deltaTime;

//         xRotation -= mouseInput.y;
//         xRotation = Mathf.Clamp(xRotation, -90f, 90f);

//         mainCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
//         playerBody.Rotate(Vector3.up * mouseInput.x);
//     }


//     private bool IsHeadsetPresent()
//     {
//         // Check all XRDisplaySubsystems to see if one is running
//         var displays = new List<XRDisplaySubsystem>();
//         SubsystemManager.GetSubsystems(displays);
//         foreach (var display in displays)
//         {
//             if (display.running)
//                 return true;
//         }
//         return false;
//     }
// }
