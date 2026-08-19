using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WorldMovementController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveDuration = 5f;
    [SerializeField] private float turnDuration = 1.5f;
    [SerializeField] private string nextSceneName = "SecondScene";

    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        //StartCoroutine(MoveSequence());
    }
    public void StartMovement()
    {
        cam = Camera.main.transform;
        StartCoroutine(MoveSequence());
    }

    IEnumerator MoveSequence()
    {
        // Capture forward ONCE — head movement won't affect it after this
        Vector3 fixedForward = Camera.main.transform.forward;
        fixedForward.y = 0f;          // keep it flat, no vertical drift
        fixedForward.Normalize();

        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            transform.position -= fixedForward * moveSpeed * Time.deltaTime;
            elapsed += Time.deltaTime;
            yield return null;
        }
       

        // STEP 3: Load next scene
        SceneManager.LoadScene(nextSceneName);
    }
}