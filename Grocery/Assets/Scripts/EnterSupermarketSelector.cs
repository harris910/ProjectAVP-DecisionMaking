using UnityEngine;

public class EnterSupermarketSelector : MonoBehaviour
{
    public void OnDirectPinchSelect()
    {
        EnterSupermarketManager.Instance.OnEnterPressed();
    }
}