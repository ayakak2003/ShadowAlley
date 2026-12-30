using Fusion;
using UnityEngine;

// Goes on the NetworkRunner prefab. Each client spawns its own player when the game scene loads.
public class PlayerSpawner : SimulationBehaviour, ISceneLoadDone
{
    public NetworkObject playerPrefab;
    public int gameSceneIndex = 1; // SampleScene in Build Settings
    public Vector3 spawnCenter = new Vector3(18.15f, 2.29f, 66.7f); // old Player position
    public float spawnRadius = 2f;

    public void SceneLoadDone(in SceneLoadDoneArgs info)
    {
        if (info.SceneRef != SceneRef.FromIndex(gameSceneIndex)) return;
        if (playerPrefab == null)
        {
            Debug.LogWarning("PlayerSpawner: no player prefab assigned yet.");
            return;
        }
        if (Runner.GetPlayerObject(Runner.LocalPlayer) != null) return;

        // Switch off the offline player that is saved in the scene.
        foreach (var old in GameObject.FindGameObjectsWithTag("Player"))
            if (old.GetComponent<FirstPersonController>() != null && old.GetComponent<NetworkObject>() == null)
                old.SetActive(false);

        Vector3 position = FindSpawnPoint();
        NetworkObject player = Runner.Spawn(playerPrefab, position, Quaternion.identity, Runner.LocalPlayer);
        Runner.SetPlayerObject(Runner.LocalPlayer, player);
    }

    // Pick a random free place that has floor under it, so nobody falls out of the map.
    Vector3 FindSpawnPoint()
    {
        for (int i = 0; i < 30; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 from = spawnCenter + new Vector3(offset.x, 0f, offset.y);
            if (!Physics.Raycast(from, Vector3.down, out RaycastHit hit, 10f, ~0, QueryTriggerInteraction.Ignore)) continue;
            if (hit.normal.y < 0.7f || hit.collider.GetComponentInParent<NetworkObject>() != null) continue;

            // The player is 2 m tall with its pivot in the middle.
            Vector3 p = hit.point + Vector3.up * 1.1f;
            if (Physics.CheckCapsule(p + Vector3.up * 0.5f, p - Vector3.up * 0.5f, 0.5f, ~0, QueryTriggerInteraction.Ignore)) continue;
            return p;
        }

        Debug.LogWarning("PlayerSpawner: no free floor near " + spawnCenter + ". Change Spawn Center on the NetworkRunner prefab.");
        return spawnCenter;
    }
}
