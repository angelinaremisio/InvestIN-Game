using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleNPCMovement : MonoBehaviour
{
    public float movementSpeed = 3f; // Speed of NPC movement
    public float rotationSpeed;
    [SerializeField] private Transform player; // Reference to the player's Transform component
    private Rigidbody npcRigidbody; // Reference to the NPC's Rigidbody component



    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player == null)
        {
            Debug.LogError("Player object not found! Make sure the player has the 'Player' tag.");
        }
        npcRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (player != null)
        {
            // Calculate the direction from the NPC to the player
            Vector3 directionToPlayer = player.position - transform.position;
            directionToPlayer.y = 0f; // Keep the movement on the same plane (don't move up or down)

            // Rotate the NPC to face the player
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(directionToPlayer), rotationSpeed * Time.deltaTime);

            // Move the NPC toward the player
            //npcRigidbody.velocity = directionToPlayer.normalized * movementSpeed;
            transform.position += directionToPlayer * (movementSpeed * Time.deltaTime);
        }
        else
        {
            // If the player is not found, stop moving
            npcRigidbody.velocity = Vector3.zero;
        }
    }
}
