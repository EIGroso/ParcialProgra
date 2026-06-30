using Fusion;
using UnityEngine;

public class ObjectiveManager : NetworkBehaviour
{
    [SerializeField] private HealthHandler torreIntermedia;

    public bool Bloqueado
    {
        get
        {
            if (torreIntermedia == null) return false;
            return !torreIntermedia.EstaMuerto;
        }
    }
}