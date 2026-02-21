using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroCanvasController : MonoBehaviour
{
    public GameObject introCanvas; // Reference to the Intro canvas game object

    // Start is called before the first frame update
    void Start()
    {
        // Enable the Intro canvas
        introCanvas.SetActive(true);

        // Call the method to disable the Intro canvas after 5 seconds
        Invoke("DisableIntroCanvas", 8f);
    }

    // Method to disable the Intro canvas
    void DisableIntroCanvas()
    {
        introCanvas.SetActive(false);
    }
}
