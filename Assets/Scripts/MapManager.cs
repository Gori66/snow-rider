using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public GameObject chunkPrefab;
    public int maxChunksOnScreen = 5;
    public float chunkLength = 50f;
    public PlayerController player;
    public bool isScrolling = false; // wird vom TitleScreenManager auf true gesetzt

    [Header("Geschwindigkeit")]
    public float startSpeed = 15f;          // Startgeschwindigkeit
    public float maxSpeed = 40f;            // Obergrenze
    public float accelerationPerSecond = 0.3f; // Wie viel schneller pro Sekunde

    // Aktuelle Basisgeschwindigkeit (wird vom PlayerController gelesen)
    public float baseScrollSpeed { get; private set; }
    
    private List<GameObject> activeChunks = new List<GameObject>();
    private float spawnZ = 0f;

    public float CurrentScrollSpeed { get; private set; }

    void Start()
    {
        baseScrollSpeed = startSpeed;

        // Erste Chunks zum Start generieren
        for (int i = 0; i < maxChunksOnScreen; i++)
        {
            SpawnChunk();
        }
    }

    void Update()
    {
        if(!isScrolling) return;
        
        // Mit der Zeit schneller werden, bis maxSpeed erreicht ist
        baseScrollSpeed = Mathf.MoveTowards(baseScrollSpeed, maxSpeed, accelerationPerSecond * Time.deltaTime);

        // Effektive Geschwindigkeit basierend auf dem Einlenk-Winkel berechnen
        float angleRad = player.currentRotationY * Mathf.Deg2Rad;
        CurrentScrollSpeed = baseScrollSpeed * Mathf.Cos(angleRad);

        // Bewege alle aktiven Chunks auf den Spieler zu (entgegen der Z-Achse)
        for (int i = activeChunks.Count - 1; i >= 0; i--)
        {
            GameObject chunk = activeChunks[i];
            chunk.transform.Translate(Vector3.back * CurrentScrollSpeed * Time.deltaTime, Space.World);

            // Wenn ein Chunk hinter den Spieler geraten ist, löschen und neuen vorne spawnen
            if (chunk.transform.position.z < -chunkLength)
            {
                activeChunks.RemoveAt(i);
                Destroy(chunk);
                SpawnChunk();
            }
        }
    }

    void SpawnChunk()
    {
        // Berechne die Position für den nächsten Chunk
        Vector3 spawnPos = new Vector3(0, 0, spawnZ);
        
        if (activeChunks.Count > 0)
        {
            // Setze den neuen Chunk direkt an das Ende des am weitesten entfernten Chunks
            float highestZ = activeChunks[activeChunks.Count - 1].transform.position.z;
            spawnPos = new Vector3(0, 0, highestZ + chunkLength);
        }

        GameObject newChunk = Instantiate(chunkPrefab, spawnPos, Quaternion.identity);
        activeChunks.Add(newChunk);
        
        // Erhöhe den Startwert für das allererste Setup
        spawnZ += chunkLength;
    }
}