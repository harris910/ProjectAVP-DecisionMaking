using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardMovement : MonoBehaviour
{
    public MasterVariables masterVars; // Reference to configuration manager for walkSpeed
    private CharacterController controller;
    private Vector2 currentInputVector = Vector2.zero;

    private void Start()
    {
        //controller = GetComponent<CharacterController>();
        controller = GetComponent<UnityEngine.CharacterController>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        // Read input when pressed or held down
        currentInputVector = context.ReadValue<Vector2>();
        
        // Optional: reset on release
        if (context.canceled)
        {
            currentInputVector = Vector2.zero;
        }
    }

    private void Update()
    {
        Vector3 move = new Vector3(currentInputVector.x, 0, currentInputVector.y);
        controller.Move(move * masterVars.walkSpeed * Time.deltaTime);
    }
}