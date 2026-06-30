using Fusion;
using UnityEngine;

public class PlayerMelee : NetworkBehaviour
{
    public Transform puntoDeAtaque;
    public float radio = 1.5f;
    public int daño = 25;
    [Networked] private TickTimer Cooldown { get; set; }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasInputAuthority) return;

        if (!GetInput(out MyNetworkInput input) || !input.Botones.IsSet(MyButtons.Disparo)) return;

        if (Cooldown.ExpiredOrNotRunning(Runner))
        {
            Cooldown = TickTimer.CreateFromSeconds(Runner, 0.5f);

            int miEquipo = GetComponent<HealthHandler>().IdEquipo;

            Collider[] hits = Physics.OverlapSphere(puntoDeAtaque.position, radio);
            foreach (var hit in hits)
            {
                if (hit.gameObject == gameObject) continue;

                if (hit.TryGetComponent<HealthHandler>(out var saludEnemiga))
                {
                    if (saludEnemiga.IdEquipo != 0 && saludEnemiga.IdEquipo != miEquipo)
                    {
                        RPC_HacerDaño(hit.GetComponent<NetworkObject>(), daño);
                        break;
                    }
                }
            }
        }
    }

    [Rpc(RpcSources.InputAuthority, RpcTargets.StateAuthority)]
    void RPC_HacerDaño(NetworkObject target, int daño)
    {
        if (target == null) return;

        var salud = target.GetComponent<HealthHandler>();
        if (salud == null) return;

        var atacante = GetComponent<HealthHandler>();
        if (atacante == null) return;

        if (salud.IdEquipo == 0 || salud.IdEquipo == atacante.IdEquipo) return;

        if (target.TryGetComponent<ObjectiveManager>(out var obj))
        {
            if (obj.Bloqueado) return;
        }

        salud.AplicarDaño(daño);
    }
}