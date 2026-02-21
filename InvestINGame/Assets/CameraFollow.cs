using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Reference to the character's Transform component
    public float height = 10f; // Camera height above the character
    public float distance = 10f; // Camera distance from the character

    void LateUpdate()
    {
        if (target != null)
        {
            // Calculate the camera position based on the character's position and the specified height and distance
            Vector3 cameraPosition = target.position;
            cameraPosition.y += height;
            cameraPosition.z -= distance;

            // Update the camera position and rotation to look at the character
            transform.position = cameraPosition;
            transform.LookAt(target.position);
        }
    }
}
