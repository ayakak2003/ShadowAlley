using Fusion;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One-time helper: Tools > ShadowAlley > Build Lobby. Safe to delete after use.
public static class LobbySetupTool
{
    const string MenuScene = "Assets/Scenes/MainMenuScene.unity";
    const string PlayerPrefab = "Assets/Player/Player.prefab";
    const string RunnerPrefab = "Assets/Player/NetworkRunner.prefab";
    const string RealSettings = "Assets/Photon/Fusion/Resources/PhotonAppSettings.asset";
    const string CopiedSettings = "Assets/Player/PhotonAppSettings.asset";

    [MenuItem("Tools/ShadowAlley/Build Lobby")]
    static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Fail("Stop Play mode first, then try again.");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene scene = EditorSceneManager.OpenScene(MenuScene, OpenSceneMode.Single);

        if (Object.FindAnyObjectByType<LobbyManager>(FindObjectsInactive.Include) != null)
        {
            Fail("This scene already has a LobbyManager. Delete it and LobbyPanel first to rebuild.");
            return;
        }

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Fail("No object named Canvas was found in MainMenuScene.");
            return;
        }

        NetworkRunner runner = GetRunnerPrefab();
        if (runner == null)
        {
            Fail("Could not make the NetworkRunner prefab. Check that Player.prefab has a Network Object.");
            return;
        }

        // The panel sits between the title and the Exit button.
        var panel = new GameObject("LobbyPanel", typeof(RectTransform));
        panel.layer = canvas.layer;
        panel.transform.SetParent(canvas.transform, false);
        Place(panel, 0, -15, 620, 230);

        var sprites = new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd")
        };

        var statusObject = new GameObject("StatusText", typeof(RectTransform));
        var status = statusObject.AddComponent<TextMeshProUGUI>();
        Attach(statusObject, panel, 0, 75, 620, 70);
        status.text = "Create a room or enter a code";
        status.fontSize = 26;
        status.alignment = TextAlignmentOptions.Center;
        status.color = Color.white;
        status.raycastTarget = false;

        Button create = MakeButton("CreateButton", "Create", sprites, panel, -205, 10, 190);
        Button join = MakeButton("JoinButton", "Join", sprites, panel, 205, 10, 190);
        Button start = MakeButton("StartButton", "Start Game", sprites, panel, 0, -60, 300);

        GameObject inputObject = TMP_DefaultControls.CreateInputField(sprites);
        inputObject.name = "CodeInput";
        Attach(inputObject, panel, 0, 10, 190, 55);
        var input = inputObject.GetComponent<TMP_InputField>();
        input.contentType = TMP_InputField.ContentType.IntegerNumber;
        input.characterLimit = 5;
        input.pointSize = 24;
        ((TMP_Text)input.placeholder).text = "Room code";

        var lobby = new GameObject("LobbyManager").AddComponent<LobbyManager>();
        lobby.runnerPrefab = runner;
        lobby.codeInput = input;
        lobby.statusText = status;
        lobby.startButton = start.gameObject;

        UnityEventTools.AddPersistentListener(create.onClick, lobby.CreateRoom);
        UnityEventTools.AddPersistentListener(join.onClick, lobby.JoinRoom);
        UnityEventTools.AddPersistentListener(start.onClick, lobby.StartGame);

        Transform play = canvas.transform.Find("Play");
        if (play != null) play.gameObject.SetActive(false);

        // LobbyManager creates the runner from the prefab, so the scene must not hold one.
        foreach (var old in Object.FindObjectsByType<NetworkRunner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(old.gameObject);

        bool hasAppId = FixAppId();

        EditorSceneManager.MarkSceneDirty(scene);
        bool saved = EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = lobby.gameObject;

        EditorUtility.DisplayDialog("Lobby",
            (saved ? "Lobby built and saved." : "Lobby built, but the scene was NOT saved. Press Ctrl+S.") +
            (hasAppId ? "\nApp ID is set. Press Play, then Create."
                      : "\nApp ID is still empty. Paste it into " + RealSettings), "OK");
    }

    static NetworkRunner GetRunnerPrefab()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RunnerPrefab);
        if (prefab == null)
        {
            var player = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefab);
            var playerObject = player != null ? player.GetComponent<NetworkObject>() : null;
            if (playerObject == null) return null;

            var temp = new GameObject("NetworkRunner");
            temp.AddComponent<NetworkRunner>();
            temp.AddComponent<NetworkSceneManagerDefault>();
            var spawner = temp.AddComponent<PlayerSpawner>();

            // Keep the values already set on the runner in the scene.
            var existing = Object.FindAnyObjectByType<PlayerSpawner>(FindObjectsInactive.Include);
            foreach (var s in Object.FindObjectsByType<PlayerSpawner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (s != spawner) existing = s;
            if (existing != null && existing != spawner) EditorUtility.CopySerialized(existing, spawner);
            if (spawner.playerPrefab == null) spawner.playerPrefab = playerObject;

            prefab = PrefabUtility.SaveAsPrefabAsset(temp, RunnerPrefab);
            Object.DestroyImmediate(temp);
        }
        return prefab != null ? prefab.GetComponent<NetworkRunner>() : null;
    }

    // Copies the App ID from the duplicate settings file into the one Fusion uses.
    // Never replaces an ID that is already there, and leaves the duplicate alone.
    static bool FixAppId()
    {
        var real = AssetDatabase.LoadMainAssetAtPath(RealSettings);
        if (real == null) return false;
        var target = new SerializedObject(real);
        SerializedProperty id = target.FindProperty("AppSettings.AppIdFusion");
        if (id == null) return false;
        if (!string.IsNullOrEmpty(id.stringValue)) return true;

        var copy = AssetDatabase.LoadMainAssetAtPath(CopiedSettings);
        if (copy == null) return false;
        var source = new SerializedObject(copy);
        id.stringValue = source.FindProperty("AppSettings.AppIdFusion").stringValue;
        SerializedProperty region = target.FindProperty("AppSettings.FixedRegion");
        if (string.IsNullOrEmpty(region.stringValue))
            region.stringValue = source.FindProperty("AppSettings.FixedRegion").stringValue;

        target.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(real);
        AssetDatabase.SaveAssetIfDirty(real);
        return !string.IsNullOrEmpty(id.stringValue);
    }

    static Button MakeButton(string name, string label, TMP_DefaultControls.Resources sprites,
        GameObject panel, float x, float y, float width)
    {
        GameObject go = TMP_DefaultControls.CreateButton(sprites);
        go.name = name;
        Attach(go, panel, x, y, width, 55);
        var text = go.GetComponentInChildren<TMP_Text>();
        text.text = label;
        text.fontSize = 26;
        return go.GetComponent<Button>();
    }

    static void Attach(GameObject go, GameObject parent, float x, float y, float w, float h)
    {
        go.transform.SetParent(parent.transform, false);
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = parent.layer;
        Place(go, x, y, w, h);
    }

    static void Place(GameObject go, float x, float y, float w, float h)
    {
        var rect = (RectTransform)go.transform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    static void Fail(string message) { EditorUtility.DisplayDialog("Lobby", message, "OK"); }
}
