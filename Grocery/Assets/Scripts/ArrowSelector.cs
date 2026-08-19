using UnityEngine;

public class ArrowSelector : MonoBehaviour
{
    public string arrowLabel;
    public GameObject canvasToOpen;

    public void OnDirectPinchSelect()
    {
        Debug.Log(arrowLabel + " clicked");
        PlayerMovement.Instance.MoveTo(transform.position, OnArrived);
    }

    private void OnArrived()
    {
        if (canvasToOpen != null)
            canvasToOpen.SetActive(true);
    }
}