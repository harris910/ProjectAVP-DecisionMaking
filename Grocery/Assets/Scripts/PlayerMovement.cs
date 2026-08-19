using UnityEngine;
using System.Collections;
using System;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;

    [Header("Movement Settings")]
    public float moveSpeed = 4f;

    private bool isMoving = false;

    void Awake()
    {
        Instance = this;
    }

    public void MoveTo(Vector3 destination, Action onArrived = null)
    {
        //if (isMoving) StopAllCoroutines();
        StartCoroutine(SmoothMove(destination, onArrived));
    }

    private IEnumerator SmoothMove(Vector3 destination, Action onArrived)
    {
        isMoving = true;

        Vector3 start = transform.position;
        destination.y = start.y;

        float totalDistance = Vector3.Distance(start, destination);
        if (totalDistance < 0.01f)
        {
            isMoving = false;
            onArrived?.Invoke();
            yield break;
        }

        float elapsed = 0f;
        float duration = totalDistance / moveSpeed;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.position = Vector3.Lerp(start, destination, t);
            yield return null;
        }
        // Vector3 fixedDirection = (destination - start).normalized;
        // while (elapsed < duration)
        // {
        //     transform.position += fixedDirection * moveSpeed * Time.deltaTime;
        //     elapsed += Time.deltaTime;
        //     yield return null;
        // }

        transform.position = destination;
        isMoving = false;
        onArrived?.Invoke();
    }

    
}





