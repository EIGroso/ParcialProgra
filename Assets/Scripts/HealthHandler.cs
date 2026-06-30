using Fusion;
using UnityEngine;
using UnityEngine.UI;

public class HealthHandler : NetworkBehaviour
{
    [Networked] public int VidaActual { get; set; } = 100;
    [Networked] public bool EstaMuerto { get; set; }
    [Networked] public int IdEquipo { get; set; }

    public Slider barraVida;

    public override void FixedUpdateNetwork()
    {
        if (barraVida != null) barraVida.value = VidaActual;

        if (!EstaMuerto && VidaActual <= 0)
        {
            EstaMuerto = true;
            gameObject.SetActive(false);
        }
    }

    public void AplicarDaño(int daño)
    {
        if (!Object.HasStateAuthority) return;
        if (EstaMuerto) return;

        VidaActual -= daño;
    }
}