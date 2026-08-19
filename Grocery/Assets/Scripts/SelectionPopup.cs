// using UnityEngine;
// using TMPro;
// using System.Collections;

// public class SelectionPopup : MonoBehaviour
// {
//     public static SelectionPopup Instance;

//     [Header("UI References")]
//     public GameObject popupCanvas;
//     public TextMeshProUGUI itemNameText;

//     public float displayDuration = 2f;

//     void Awake()
//     {
//         Instance = this;
//         //popupCanvas.SetActive(false);
//     }

//     public void ShowPopup(string itemName)
//     {
//         itemNameText.text = itemName + " added to cart!";
//         Debug.Log("Showing popup for: " + itemName);
//         popupCanvas.SetActive(true);
//         //StopAllCoroutines();
//         StartCoroutine(AutoHide());
//     }

//     private IEnumerator AutoHide()
//     {
//         yield return new WaitForSeconds(displayDuration);
//         popupCanvas.SetActive(false);
//     }
// }

using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class SelectionPopup : MonoBehaviour
{
    public static SelectionPopup Instance;

    [Header("UI References")]
    public GameObject popupCanvas;
    public TextMeshProUGUI itemNameText;

    public float displayDuration = 2f;

    void Awake()
    {
        Instance = this;
    }

    public void ShowPopup(string itemName)
    {
        itemNameText.text = itemName + " added to cart!";
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // ADD THIS
        Debug.Log($"[{timestamp}] Showing popup for: {itemName}");       // CHANGED
        popupCanvas.SetActive(true);
        StartCoroutine(AutoHide());
    }

    private IEnumerator AutoHide()
    {
        yield return new WaitForSeconds(displayDuration);
        popupCanvas.SetActive(false);
    }
}