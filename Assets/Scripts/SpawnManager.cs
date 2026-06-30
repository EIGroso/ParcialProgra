using Fusion;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }

    [SerializeField] private NetworkPrefabRef jugadorPrefab;
    [SerializeField] private Transform spawnEquipo1;
    [SerializeField] private Transform spawnEquipo2;

    public NetworkPrefabRef JugadorPrefab => jugadorPrefab;
    public Transform SpawnEquipo1 => spawnEquipo1;
    public Transform SpawnEquipo2 => spawnEquipo2;

    void Awake()
    {
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
