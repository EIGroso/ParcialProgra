using Fusion;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    [Networked] public bool JuegoTerminado { get; set; }
    [Networked] public int EquipoGanador { get; set; }

    private ObjectiveManager[] torres;

    public override void Spawned()
    {
        torres = FindObjectsByType<ObjectiveManager>(FindObjectsSortMode.None);
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        if (JuegoTerminado) return;

        int torresEquipo1 = 0;
        int torresEquipo2 = 0;

        int muertasEquipo1 = 0;
        int muertasEquipo2 = 0;

        foreach (var t in torres)
        {
            if (t == null) continue;

            var health = t.GetComponent<HealthHandler>();
            if (health == null) continue;

            if (health.IdEquipo == 1)
            {
                torresEquipo1++;
                if (health.EstaMuerto) muertasEquipo1++;
            }

            if (health.IdEquipo == 2)
            {
                torresEquipo2++;
                if (health.EstaMuerto) muertasEquipo2++;
            }
        }

        if (torresEquipo1 > 0 && muertasEquipo1 == torresEquipo1)
        {
            JuegoTerminado = true;
            EquipoGanador = 2;
        }

        if (torresEquipo2 > 0 && muertasEquipo2 == torresEquipo2)
        {
            JuegoTerminado = true;
            EquipoGanador = 1;
        }
    }
}