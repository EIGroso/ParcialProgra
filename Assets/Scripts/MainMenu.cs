using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelServidores;

    public async void AbrirBusquedaPartidas()
    {
        panelPrincipal.SetActive(false);
        panelServidores.SetActive(true);

        if (LobbyManager.Instance != null)
            await LobbyManager.Instance.ConnectToLobby();
    }

    public void VolverAlPanelPrincipal()
    {
        panelServidores.SetActive(false);
        panelPrincipal.SetActive(true);
    }

    public void Salir()
    {
        Application.Quit();
    }
}
