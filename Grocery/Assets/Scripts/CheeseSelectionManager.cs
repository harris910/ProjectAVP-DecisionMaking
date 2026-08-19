using UnityEngine;

public class CheeseSelectionManager : MonoBehaviour
{
    public static CheeseSelectionManager Instance;

    [Header("Option GameObjects")]
    public GameObject option1;
    public GameObject option2;
    public GameObject option3;

    [Header("Flow")]
    public GameObject selectionCanvas;
    public GameObject propToDisable;
    public Transform startPosition;

    private GameObject currentSelection;

    void Awake()
    {
        Instance = this;
    }

    public void OnOptionSelected(string name, float price, GameObject selected)
    {
        // Reset scale on all
        if (option1) option1.transform.localScale = Vector3.one;
        if (option2) option2.transform.localScale = Vector3.one;
        if (option3) option3.transform.localScale = Vector3.one;

        // Mark selected
        selected.transform.localScale = new Vector3(1.08f, 1.08f, 1.08f);
        currentSelection = selected;

        Debug.Log("FINAL SELECTION: " + name + " at $" + price);
    }

    public void ConfirmSelection()
    {
        if (currentSelection == null) return;

        // Destroy the canvas
        if (selectionCanvas != null)
            Destroy(selectionCanvas);

        //Disable the prop
        if (propToDisable != null)
            propToDisable.SetActive(false);

        // Move player back to start
        if (startPosition != null)
            PlayerMovement.Instance.MoveTo(startPosition.position);
    }

    public string GetSelectedCheese()
    {
        return currentSelection != null
            ? currentSelection.GetComponent<CheeseOptionSelector>().cheeseName
            : null;
    }
}