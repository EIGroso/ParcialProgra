using System;
using UnityEngine;

public class PhotonManager : MonoBehaviour
{
    public static PhotonManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public async void StartCustomGame(string serverName, int playerCount, bool isPrivate, Action<string> onError, Action onSuccess = null)
    {
        if (LobbyManager.Instance == null || !LobbyManager.Instance.IsConnectedToLobby)
        {
            string msg = "No hay conexión al servidor de Photon. Conéctate al lobby primero.";
            Debug.LogWarning($"[PhotonManager] StartCustomGame bloqueado: {msg}");
            onError?.Invoke(msg);
            return;
        }

        if (string.IsNullOrEmpty(serverName))
        {
            onError?.Invoke("Falta el nombre del servidor.");
            return;
        }

        if (playerCount < 2 || playerCount > 10)
        {
            onError?.Invoke("La cantidad de jugadores debe estar entre 2 y 10.");
            return;
        }

        Debug.Log($"[PhotonManager] StartCustomGame -> Sala: {serverName} | MaxJugadores: {playerCount} | Privada: {isPrivate}");

        var resultado = await LobbyManager.Instance.CreateSession(serverName, playerCount, isPrivate);

        if (!resultado.Ok)
        {
            string msg = $"Error al crear la sala '{serverName}': {resultado.ShutdownReason}";
            Debug.LogError($"[PhotonManager] {msg}");
            onError?.Invoke(msg);
        }
        else
        {
            Debug.Log($"[PhotonManager] Sala '{serverName}' creada exitosamente con {playerCount} jugadores.");
            onSuccess?.Invoke();
        }
    }

    public async void JoinSpecificSession(string sessionName)
    {
        if (LobbyManager.Instance == null)
        {
            Debug.LogError("[PhotonManager] LobbyManager no está disponible.");
            return;
        }

        Debug.Log($"[PhotonManager] JoinSpecificSession -> {sessionName}");

        var resultado = await LobbyManager.Instance.JoinSession(sessionName);

        if (!resultado.Ok)
            Debug.LogError($"[PhotonManager] Error al unirse a '{sessionName}': {resultado.ShutdownReason}");
        else
            Debug.Log($"[PhotonManager] Conexión exitosa a la sesión: {sessionName}");
    }
}
