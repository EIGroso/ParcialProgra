using Fusion;
using Fusion.Sockets;
using System.Collections.Generic;
using UnityEngine;

public class RunnerCallbacks : MonoBehaviour, INetworkRunnerCallbacks
{
    public NetworkPrefabRef jugadorPrefab;
    public Transform spawnPointEquipo1;
    public Transform spawnPointEquipo2;

    private int contadorEquipo1;
    private int contadorEquipo2;

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer) return;

        var sm = SpawnManager.Instance;
        NetworkPrefabRef prefab = sm != null ? sm.JugadorPrefab : jugadorPrefab;
        Transform sp1 = sm != null ? sm.SpawnEquipo1 : spawnPointEquipo1;
        Transform sp2 = sm != null ? sm.SpawnEquipo2 : spawnPointEquipo2;

        if (prefab.Equals(default(NetworkPrefabRef)))
        {
            Debug.LogError("[RunnerCallbacks] JugadorPrefab no configurado. Añade un SpawnManager a la escena 'juego'.");
            return;
        }

        int equipo = contadorEquipo1 <= contadorEquipo2 ? 1 : 2;
        if (equipo == 1) contadorEquipo1++;
        else contadorEquipo2++;

        Transform punto = equipo == 1 ? sp1 : sp2;
        Vector3 pos = punto != null ? punto.position : Vector3.zero;
        Quaternion rot = punto != null ? punto.rotation : Quaternion.identity;

        var obj = runner.Spawn(prefab, pos, rot, player);
        runner.SetPlayerObject(player, obj);

        var health = obj.GetComponent<HealthHandler>();
        if (health != null) health.IdEquipo = equipo;
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (runner.TryGetPlayerObject(player, out var obj))
            runner.Despawn(obj);
    }

    public void OnInput(NetworkRunner runner, NetworkInput input) { }
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, System.ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
}
