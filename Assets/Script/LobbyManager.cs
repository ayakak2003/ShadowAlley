using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Goes on an object in MainMenuScene. Creates/joins a room, then starts the game for everyone.
public class LobbyManager : MonoBehaviour
{
    public NetworkRunner runnerPrefab;
    public TMP_InputField codeInput;
    public TMP_Text statusText;
    public GameObject startButton;
    public int maxPlayers = 4;
    public int gameSceneIndex = 1; // SampleScene in Build Settings

    private NetworkRunner runner;
    private bool busy;
    private bool inRoom;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        startButton.SetActive(false);
        statusText.text = "Create a room or enter a code";
    }

    public void CreateRoom() { Connect(Random.Range(10000, 100000).ToString(), false); }
    public void JoinRoom() { Connect(codeInput.text.Trim(), true); }

    async void Connect(string code, bool joining)
    {
        if (busy || inRoom) return;
        if (string.IsNullOrEmpty(code))
        {
            statusText.text = "Enter a room code first";
            return;
        }

        busy = true;
        statusText.text = "Connecting...";

        // A runner can only be used once, so make a new one for each attempt.
        runner = Instantiate(runnerPrefab);
        var result = await runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Shared,
            SessionName = code,
            PlayerCount = maxPlayers,
            SceneManager = runner.GetComponent<NetworkSceneManagerDefault>()
        });

        if (this == null) return; // menu was closed while connecting

        if (!result.Ok)
        {
            statusText.text = "Failed: " + result.ShutdownReason;
        }
        else if (joining && runner.SessionInfo.PlayerCount <= 1)
        {
            // Shared Mode can create a new room when the code is wrong.
            await runner.Shutdown();
            if (this == null) return;
            statusText.text = "Room not found";
        }
        else
        {
            inRoom = true;
        }

        busy = false;
    }

    void Update()
    {
        if (!inRoom) return;

        if (runner == null || !runner.IsRunning)
        {
            inRoom = false;
            startButton.SetActive(false);
            statusText.text = "Disconnected";
            return;
        }

        statusText.text = "Code: " + runner.SessionInfo.Name +
                          "\nPlayers: " + runner.SessionInfo.PlayerCount + "/" + maxPlayers;
        startButton.SetActive(runner.IsSharedModeMasterClient);
    }

    public void StartGame()
    {
        if (!inRoom || !runner.IsSharedModeMasterClient) return;
        runner.SessionInfo.IsOpen = false; // nobody can join after the start
        runner.LoadScene(SceneRef.FromIndex(gameSceneIndex), LoadSceneMode.Single);
    }
}
