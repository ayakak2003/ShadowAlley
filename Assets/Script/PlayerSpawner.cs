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

        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        Vector3 position = spawnCenter + new Vector3(offset.x, 0f, offset.y);
        NetworkObject player = Runner.Spawn(playerPrefab, position, Quaternion.identity, Runner.LocalPlayer);
        Runner.SetPlayerObject(Runner.LocalPlayer, player);
    }
}
