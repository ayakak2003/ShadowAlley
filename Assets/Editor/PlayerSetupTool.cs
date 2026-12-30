using Fusion;
using UnityEditor;
using UnityEngine;

// One-time helper: Tools > ShadowAlley > Fix Online Player. Safe to delete after use.
public static class PlayerSetupTool
{
    const string PlayerPrefab = "Assets/Player/Player.prefab";

    [MenuItem("Tools/ShadowAlley/Fix Online Player")]
    static void Fix()
    {
        string message;
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            message = "Stop Play mode first, then try again.";
        else
        {
            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefab);
            try
            {
                var net = root.GetComponent<NetworkTransform>();
                if (root.GetComponent<NetworkObject>() == null || net == null)
                    message = "Player.prefab needs a Network Object and a Network Transform.";
                else
                {
                    if (root.GetComponent<NetworkPlayerSetup>() == null) root.AddComponent<NetworkPlayerSetup>();
                    // Needed because the player moves in Update, not FixedUpdateNetwork.
                    net.ConfigFlags |= NetworkTransform.NetworkTransformFlags.DisableSharedModeInterpolation;
                    PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefab, out bool ok);
                    message = ok ? "Online player is ready. Make a NEW build before testing." : "Could not save Player.prefab.";
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        EditorUtility.DisplayDialog("Online Player", message, "OK");
    }
}
