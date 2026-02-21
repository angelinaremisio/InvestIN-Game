using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ToggleCanvas : MonoBehaviour
{
    public TextMeshProUGUI text; // Reference to the Text (TMP) component

    private bool isVisible = false; // Flag to track the visibility of the text

    // Start is called before the first frame update
    void Start()
    {
        // Hide the background and text initially
        text.gameObject.SetActive(false);
    }

    // Method to toggle the canvas visibility when the button is pressed
    public void ToggleCanvasVisibility()
    {
        // Toggle the visibility flag
        isVisible = !isVisible;

        // Show or hide the background and text based on the visibility flag
        text.gameObject.SetActive(isVisible);
    }
}

