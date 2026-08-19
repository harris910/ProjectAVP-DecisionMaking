using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StimulusTeleporter : MonoBehaviour
{
    public BallOnSphereConstantSize sizeAdjuster;

    public float dwellTime = 2.0f;  // seconds

    // Define a consistent 3x3 grid centered on user
    private Vector2[] gridPoints = new Vector2[]
    {
        new Vector2(-40,  30), // 0 - upper left
        new Vector2(  0,  30), // 1 - upper center
        new Vector2( 40,  30), // 2 - upper right
        new Vector2(-40,   0), // 3 - mid left
        new Vector2(  0,   0), // 4 - center
        new Vector2( 40,   0), // 5 - mid right
        new Vector2(-40, -30), // 6 - lower left
        new Vector2(  0, -30), // 7 - lower center
        new Vector2( 40, -30)  // 8 - lower right
    };

    // Define custom trajectory using indices
    public int[] trajectory = new int[] {
        4, 0, 8, 2, 6, 1, 7, 3, 5, 4
    };

    void Start()
    {
        Debug.Log("[StimulusTeleporter] Starting teleport sequence.");
        StartCoroutine(TeleportSequence());
    }

    IEnumerator TeleportSequence()
    {
        foreach (int idx in trajectory)
        {
            Vector2 yawPitch = gridPoints[idx];
            Debug.Log($"[StimulusTeleporter] Moving to idx {idx} → yaw={yawPitch.x}, pitch={yawPitch.y}");
            // sizeAdjuster.yawDegrees = yawPitch.x;
            // sizeAdjuster.pitchDegrees = yawPitch.y;
            sizeAdjuster.SetDirection(yawPitch.x, yawPitch.y);

            yield return new WaitForSeconds(dwellTime);
        }
    }
}
