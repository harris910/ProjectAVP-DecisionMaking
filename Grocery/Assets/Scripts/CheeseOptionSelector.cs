using UnityEngine;
using UnityEngine.UI;

public class CheeseOptionSelector : MonoBehaviour
{
    public string cheeseName;
    public float price;
    public Image selectButtonImage;

    private Color normalColor = Color.white;
    private Color hoverColor = new Color(1f, 0f, 0f, 1f);

    public void OnDirectPinchSelect()
    {
        Debug.Log("Selected: " + cheeseName + " $" + price);
        CheeseSelectionManager.Instance
            .OnOptionSelected(cheeseName, price, gameObject);

        // Confirm immediately on pinch, or hook this to a confirm button instead
        CheeseSelectionManager.Instance.ConfirmSelection();

        SelectionPopup.Instance.ShowPopup(cheeseName);
        
    }
}