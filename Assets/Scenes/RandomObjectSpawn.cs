using UnityEngine;
using System.Collections.Generic;
public class RandomObjectSpawn : MonoBehaviour
{
  [System.Serializable]
   public class SpawnSettings
    {
        public GameObject prefab; // Object to spawn
        public Rect spawnArea = new Rect(-5, -5, 10, 10); // Rectangular spawn area (x, y, width, height)
        public int spawnCount = 10; // Number of objects to spawn
        public Vector3 offset = Vector3.zero; // Offset for spawn positions
        public Color gizmoColor = Color.green; // Color of the Gizmo for this spawn area
        public float checkRadius = 1.0f; // Radius to check for existing objects
    }

    public SpawnSettings[] spawnConfigs; // Array of spawn configurations
    private List<Vector3> occupiedPositions = new List<Vector3>(); // Tracks occupied positions

    public void Spawn(int index)
    {
        if (index < 0 || index >= spawnConfigs.Length)
        {
            Debug.LogError("Invalid spawn configuration index.");
            return;
        }

        SpawnSettings settings = spawnConfigs[index];
        int spawnedCount = 0; // Track successfully spawned objects

        while (spawnedCount < settings.spawnCount)
        {
            // Generate a random position within the specified spawn area
            float x = Random.Range(settings.spawnArea.xMin, settings.spawnArea.xMax);
            float z = Random.Range(settings.spawnArea.yMin, settings.spawnArea.yMax);

            Vector3 spawnPosition = new Vector3(x, settings.offset.y, z) + settings.offset;

            // Check if the position is already occupied
            if (IsPositionOccupied(spawnPosition, settings.checkRadius))
            {
                // Skip spawning at this position
                continue;
            }

            // Spawn the object and mark the position as occupied
            Instantiate(settings.prefab, spawnPosition, Quaternion.identity);
            occupiedPositions.Add(spawnPosition);
            spawnedCount++;
        }
    }

    private bool IsPositionOccupied(Vector3 position, float radius)
    {
        // Check for collisions with existing objects using physics
        Collider[] colliders = Physics.OverlapSphere(position, radius);
        if (colliders.Length > 0)
        {
            return true; // Position is occupied
        }

        // Optional: Check against manually tracked positions
        foreach (var occupiedPos in occupiedPositions)
        {
            if (Vector3.Distance(occupiedPos, position) < radius)
            {
                return true; // Position is within radius of an occupied position
            }
        }

        return false; // Position is free
    }

      private void OnDrawGizmos()
    {
        if (spawnConfigs == null) return;

        foreach (var settings in spawnConfigs)
        {
            if (settings == null) continue;

            Gizmos.color = settings.gizmoColor;

            // Get the spawn area's world position
            Vector3 center = new Vector3(
                settings.spawnArea.x + settings.spawnArea.width / 2 + settings.offset.x,
                settings.offset.y,
                settings.spawnArea.y + settings.spawnArea.height / 2 + settings.offset.z
            );

            // Draw a wireframe cube to represent the spawn area
            Vector3 size = new Vector3(settings.spawnArea.width, 0.1f, settings.spawnArea.height);
            Gizmos.DrawWireCube(center, size);
        }
    }
}
