using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ServerItemUI : MonoBehaviour
{
    public TMP_Text txtNombre;
    public TMP_Text txtJugadores;
    public TMP_Text txtEstado;
    public Button btnUnirse;

    private ServerData datosServidor;
    private ServerMenuManager manager;

    public void Inicializar(ServerData datos, ServerMenuManager serverManager)
    {
        datosServidor = datos;
        manager = serverManager;

        txtNombre.text = datos.nombreServidor;
        txtJugadores.text = $"{datos.jugadoresActuales}/{datos.jugadoresMaximos}";
        txtEstado.text = datos.estaDisponible ? "Disponible" : "No disponible";
        txtEstado.color = datos.estaDisponible ? Color.green : Color.red;

        btnUnirse.interactable = datos.estaDisponible;
        btnUnirse.onClick.AddListener(OnClickUnirse);
    }

    private void OnClickUnirse()
    {
        manager.EntrarAServidor(datosServidor);
    }
}
