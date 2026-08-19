// using UnityEngine;

// public class EnterSupermarketManager : MonoBehaviour
// {
//     public static EnterSupermarketManager Instance;

//     void Awake()
//     {
//         Instance = this;
//     }

//     public void OnEnterPressed()
//     {
//         Debug.Log("Enter Supermarket pressed");
//         // Load next scene or trigger transition here
//     }
// }


using UnityEngine;

public class EnterSupermarketManager : MonoBehaviour
{
    public static EnterSupermarketManager Instance;

    [Header("References")]
    public GameObject welcomeCanvas;
    public WorldMovementController worldMovementController;

    void Awake()
    {
        Instance = this;
    }

    public void OnEnterPressed()
    {
        // Close the canvas
        if (welcomeCanvas != null)
            welcomeCanvas.SetActive(false);

        // Trigger the movement + scene load
        if (worldMovementController != null)
            worldMovementController.StartMovement();
    }
}