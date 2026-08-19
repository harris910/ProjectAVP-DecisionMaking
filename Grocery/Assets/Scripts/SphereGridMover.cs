
// ////////working
// /// 
// using UnityEngine;

// public class SphereGridFollower : MonoBehaviour
// {
//     public float stayDuration = 4.0f;
//     public bool loop = true;
//     private int currentIndex = 0;
//     private float timer = 0.9f;
    
//     // 9 positions with 0.3 spacing, 1 meter distance
//     private readonly Vector3[] positions = new Vector3[9]
//     {
//         new Vector3(-0.3f,  0.15f, 1.04f), new Vector3(0f,  0.15f, 1.04f), new Vector3(0.3f,  0.15f, 1.04f),//z with 0s 1.3
//         new Vector3(-0.3f,  0f,   1.04f), new Vector3(0f,  0f,   1.04f), new Vector3(0.3f,  0f,   1.04f),
//         new Vector3(-0.3f, -0.15f, 1.04f), new Vector3(0f, -0.15f, 1.04f), new Vector3(0.3f, -0.15f, 1.04f)
//     //     new Vector3(-0.5f,  1.2f, -58f), new Vector3(0f,  1.2f, -58f), new Vector3(0.5f,  1.2f, -58f),//z with 0s
//     //     new Vector3(-0.5f,  1f,   -58f), new Vector3(0f,  1f,   -58f), new Vector3(0.5f,  1f,   -58f),
//     //     new Vector3(-0.5f, 0.7f, -58f), new Vector3(0f, 0.7f, -58f), new Vector3(0.5f, 0.7f, -58f)
//      };
    
//     void Start()
//     {
//         transform.localPosition = positions[0];
//     }
    
//     void Update()
//     {
//         timer += Time.deltaTime;
        
//         if (timer >= stayDuration)
//         {
//             timer = 0f;
//             currentIndex++;
            
//             if (currentIndex >= positions.Length)
//             {
//                 if (loop) 
//                     currentIndex = 0;
//                 else 
//                 {
//                     enabled = false;
//                     return;
//                 }
//             }
            
//             transform.localPosition = positions[currentIndex];
//         }
//     }
// }


/////attacker accuracy
using UnityEngine;

public class SphereGridFollower : MonoBehaviour
{
    [Header("Timing")]
    public float stayDuration = 4.0f;
    public bool loop = true;

    [Header("Positions (edit these directly)")]
    public Vector3[] positions = new Vector3[5]
    {
        new Vector3(-0.3f,  0.15f, 1.04f),
        new Vector3(0f,     0f, 1.04f),
        new Vector3(0.4f,  -0.05f,  1.04f),
        new Vector3(-0.2f, -0.15f, 1.04f),
        new Vector3(0.1f,   -0.2f,    1.04f)
    };

    private int currentIndex = 0;
    private float timer = 0f;

    void Start()
    {
        transform.localPosition = positions[0];
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= stayDuration)
        {
            timer = 0f;
            currentIndex++;

            if (currentIndex >= positions.Length)
            {
                if (loop)
                {
                    currentIndex = 0;
                }
                else
                {
                    enabled = false;
                    return;
                }
            }

            transform.localPosition = positions[currentIndex];
        }
    }
}