using Fusion;
using UnityEditor;
using UnityEngine;

// Prepares Player.prefab for online play. Runs by itself when the setup is missing,
// or from Tools > ShadowAlley > Fix Online Player.
public static class PlayerSetupTool
{
    const string PlayerPrefab = "Assets/Player/Player.prefab";
    const NetworkTransform.NetworkTransformFlags MoveInUpdate =
        NetworkTransform.NetworkTransformFlags.DisableSharedModeInterpolation;

    [InitializeOnLoadMethod]
    static void AutoFix() { EditorApplication.delayCall += FixIfNeeded; }

    static void FixIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
        if (prefab == null || prefab.GetComponent<NetworkObject>() == null) return;
        var net = prefab.GetComponent<NetworkTransform>();
        if (net == null) return;
        if (prefab.GetComponent<NetworkPlayerSetup>() != null && (net.ConfigFlags & MoveInUpdate) != 0) return;
        Debug.Log("[ShadowAlley] " + Fix());
    }

    [MenuItem("Tools/ShadowAlley/Fix Online Player")]
    static void FixFromMenu() { EditorUtility.DisplayDialog("Online Player", Fix(), "OK"); }

    static string Fix()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return "Stop Play mode first, then try again.";

        GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefab);
        try
        {
            var net = root.GetComponent<NetworkTransform>();
            if (root.GetComponent<NetworkObject>() == null || net == null)
                return "Player.prefab needs a Network Object and a Network Transform.";

            if (root.GetComponent<NetworkPlayerSetup>() == null) root.AddComponent<NetworkPlayerSetup>();
            // Needed because the player moves in Update, not FixedUpdateNetwork.
            net.ConfigFlags |= MoveInUpdate;
            PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefab, out bool ok);
            return ok ? "Online player is ready. Make a NEW build before testing." : "Could not save Player.prefab.";
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
}
