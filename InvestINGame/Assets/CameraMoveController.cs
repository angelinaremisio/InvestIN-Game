using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMoveController : MonoBehaviour
{
    public Transform targetPosition; // The position to which the camera will move
    public float moveDuration = 2f; // The time it takes for the camera to reach the target position
    public GameObject mainMenuCanvas; // Reference to the MainMenu canvas
    public GameObject openingCanvas;

    private bool isMoving = false;

    // Start is called before the first frame update
    void Start()
    {
        // Disable the MainMenu canvas at the start of the game
        mainMenuCanvas.SetActive(false);
        openingCanvas.SetActive(true);
    }

    void Update()
    {
        // Check for the button press to trigger camera movement
        if (Input.GetKeyDown(KeyCode.Space) && !isMoving)
        {
            StartCoroutine(MoveCameraWithDelay());
        }
    }

    private System.Collections.IEnumerator MoveCameraWithDelay()
    {
        openingCanvas.SetActive(false);

        yield return new WaitForSeconds(0.25f);

        // Start the coroutine for smooth camera movement
        StartCoroutine(MoveCameraSmoothly());

        // Enable the main menu canvas after the delay
        yield return new WaitForSeconds(2f);
        mainMenuCanvas.SetActive(true);
    }

    private System.Collections.IEnumerator MoveCameraSmoothly()
    {
        isMoving = true;
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            // Calculate the interpolation factor (0 to 1) based on time
            float t = Mathf.Clamp01(elapsedTime / moveDuration);

            // Use Vector3.Lerp for linear interpolation or Vector3.SmoothDamp for smoother interpolation
            // Choose one of the following options based on your desired effect:
            // Option 1: Linear Interpolation
            transform.position = Vector3.Lerp(startPosition, targetPosition.position, t);

            // Option 2: Smoother Interpolation using SmoothDamp
            // Vector3 currentVelocity = Vector3.zero;
            // transform.position = Vector3.SmoothDamp(startPosition, targetPosition.position, ref currentVelocity, moveDuration);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure the camera reaches the exact target position
        transform.position = targetPosition.position;
        isMoving = false;
    }
}

