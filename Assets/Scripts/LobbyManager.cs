using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class LobbyManager : MonoBehaviour, INetworkRunnerCallbacks
{
    public static LobbyManager Instance { get; private set; }

    private NetworkRunner _runner;
    private List<SessionInfo> _cachedSessions = new();

    public event Action<List<SessionInfo>> OnSessionsUpdated;
    public bool IsConnectedToLobby { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public async Task ConnectToLobby()
    {
        if (_runner != null && IsConnectedToLobby) return;

        await ShutdownRunner();

        _runner = new GameObject("LobbyRunner").AddComponent<NetworkRunner>();
        DontDestroyOnLoad(_runner.gameObject);
        _runner.AddCallbacks(this);

        var result = await _runner.JoinSessionLobby(SessionLobby.ClientServer);
        IsConnectedToLobby = result.Ok;

        if (!result.Ok)
            Debug.LogWarning("[LobbyManager] No se pudo conectar al lobby: " + result.ShutdownReason);
    }

    public async Task<StartGameResult> CreateSession(string sessionName, int maxPlayers, bool isPrivate)
    {
        await ShutdownRunner();

        var go = new GameObject("Runner");
        DontDestroyOnLoad(go);

        _runner = go.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true;
        _runner.AddCallbacks(this);

        var callbacks = go.AddComponent<RunnerCallbacks>();
        _runner.AddCallbacks(callbacks);

        var sceneManager = go.AddComponent<NetworkSceneManagerDefault>();

        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Host,
            SessionName = sessionName,
            PlayerCount = maxPlayers,
            IsVisible = !isPrivate,
            Scene = SceneRef.FromIndex(1),
            SceneManager = sceneManager
        });

        return result;
    }

    public async Task<StartGameResult> JoinSession(string sessionName)
    {
        await ShutdownRunner();

        var go = new GameObject("Runner");
        DontDestroyOnLoad(go);

        _runner = go.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true;
        _runner.AddCallbacks(this);

        var callbacks = go.AddComponent<RunnerCallbacks>();
        _runner.AddCallbacks(callbacks);

        var sceneManager = go.AddComponent<NetworkSceneManagerDefault>();

        var result = await _runner.StartGame(new StartGameArgs
        {
            GameMode = GameMode.Client,
            SessionName = sessionName,
            Scene = SceneRef.FromIndex(1),
            SceneManager = sceneManager
        });

        return result;
    }

    public async Task Disconnect()
    {
        IsConnectedToLobby = false;
        await ShutdownRunner();
    }

    private async Task ShutdownRunner()
    {
        if (_runner == null) return;

        var r = _runner;
        _runner = null;

        await r.Shutdown();

        if (r != null && r.gameObject != null)
            Destroy(r.gameObject);
    }

    public List<SessionInfo> GetCachedSessions() => new List<SessionInfo>(_cachedSessions);

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        var data = new MyNetworkInput();
        data.DireccionMovimiento = new Vector3(
            Input.GetAxisRaw("Horizontal"), 0f,
            Input.GetAxisRaw("Vertical")).normalized;
        data.Botones.Set(MyButtons.Disparo, Input.GetMouseButton(0));

        var cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
        data.RotacionY = cam != null ? cam.RotX : 0f;

        input.Set(data);
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        _cachedSessions = new List<SessionInfo>(sessionList);
        OnSessionsUpdated?.Invoke(_cachedSessions);
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        IsConnectedToLobby = false;
        if (_runner == runner)
        {
            _runner = null;
            if (runner != null && runner.gameObject != null)
                Destroy(runner.gameObject);
        }
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}
