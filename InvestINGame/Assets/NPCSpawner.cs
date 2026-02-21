using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    public GameObject npcPrefab; // The NPC prefab to spawn
    public GameObject npc2Prefab; // The NPC2 prefab to spawn
    public GameObject bossPrefab; // The Boss prefab to spawn
    public GameObject crops; // Reference to the "Crops" GameObject that holds the crop locations
    public GameObject winningScreen; // Reference to the winning screen GameObject

    public float spawnInterval = 8f; // Time interval between NPC spawns
    public float initialDelay = 10f; // Initial delay before the first NPC spawn

    private Transform[] cropLocations; // Array to store the positions of crop locations
    private int currentRound = 0; // Track the current round
    private bool isBossSpawned = false; // Track if the boss is already spawned

    // Start is called before the first frame update
    void Start()
    {
        winningScreen.SetActive(false);

        // Get all the child transform positions (crop locations) of the "Crops" GameObject
        int childCount = crops.transform.childCount;
        cropLocations = new Transform[childCount];
        for (int i = 0; i < childCount; i++)
        {
            cropLocations[i] = crops.transform.GetChild(i);
        }

        // Start the coroutine to spawn NPCs after the initial delay
        StartCoroutine(SpawnNPCsWithInitialDelay());
    }

    // Coroutine to spawn NPCs after an initial delay
    private System.Collections.IEnumerator SpawnNPCsWithInitialDelay()
    {
        // Wait for the initial delay
        yield return new WaitForSeconds(initialDelay);

        // Start spawning NPCs for round 1 (5 NPCs)
        currentRound = 1;
        yield return StartCoroutine(SpawnNPCs(5));

        // Wait for the NPCs from the first round to be defeated
        while (GameObject.FindGameObjectWithTag("NPC") != null)
        {
            yield return null;
        }

        // Start spawning NPCs for round 2 (5 NPCs and 5 NPC2s)
        currentRound = 2;
        yield return StartCoroutine(SpawnNPCs(5));
        yield return StartCoroutine(SpawnNPC2s(5));

        // Wait for the NPCs and NPCs2 from the second round to be defeated
        while (GameObject.FindGameObjectWithTag("NPC") != null || GameObject.FindGameObjectWithTag("NPC2") != null)
        {
            yield return null;
        }

        // Start spawning the Boss for the final round
        currentRound = 3;
        yield return new WaitForSeconds(2f); // Wait for 2 seconds before spawning the boss
        yield return StartCoroutine(SpawnBoss());
    }

    // Coroutine to spawn NPCs at regular intervals
    private System.Collections.IEnumerator SpawnNPCs(int count)
    {
        int spawnedCount = 0;

        while (spawnedCount < count)
        {
            // Randomly select a crop location to spawn the NPC
            int randomIndex = Random.Range(0, cropLocations.Length);
            Vector3 spawnPosition = cropLocations[randomIndex].position;

            // Instantiate the NPC at the selected crop location
            Instantiate(npcPrefab, spawnPosition, Quaternion.identity);

            spawnedCount++;
            // Wait for the specified spawnInterval before spawning the next NPC
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // Coroutine to spawn NPC2s at regular intervals
    private System.Collections.IEnumerator SpawnNPC2s(int count)
    {
        int spawnedCount = 0;

        while (spawnedCount < count)
        {
            // Randomly select a crop location to spawn the NPC2
            int randomIndex = Random.Range(0, cropLocations.Length);
            Vector3 spawnPosition = cropLocations[randomIndex].position;

            // Instantiate the NPC2 at the selected crop location
            Instantiate(npc2Prefab, spawnPosition, Quaternion.identity);

            spawnedCount++;
            // Wait for the specified spawnInterval before spawning the next NPC2
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    // Coroutine to spawn the Boss
    private System.Collections.IEnumerator SpawnBoss()
    {
        if (!isBossSpawned)
        {
            // Randomly select a crop location to spawn the Boss
            int randomIndex = Random.Range(0, cropLocations.Length);
            Vector3 spawnPosition = cropLocations[randomIndex].position;

            // Instantiate the Boss at the selected crop location
            Instantiate(bossPrefab, spawnPosition, Quaternion.identity);

            isBossSpawned = true;

            // Wait until the Boss is defeated before showing the winning screen
            while (GameObject.FindGameObjectWithTag("Boss") != null)
            {
                yield return null;
            }

            // Show the winning screen
            winningScreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }
    }
}

