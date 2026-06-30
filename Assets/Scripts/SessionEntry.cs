using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionEntry : MonoBehaviour
{
    [SerializeField] private TMP_Text textoNombreServidor;
    [SerializeField] private TMP_Text textoJugadores;
    [SerializeField] private TMP_Text textoModoJuego;
    [SerializeField] private TMP_Text textoNombreMapa;
    [SerializeField] private Button btnUnirse;

    private string nombreSesion;

    public void SetInfo(string serverName, string gameMode, string mapName, int actualPlayers, int maxPlayers)
    {
        nombreSesion = serverName;
        textoNombreServidor.text = serverName;
        textoModoJuego.text = gameMode;
        textoNombreMapa.text = mapName;
        textoJugadores.text = $"Jugadores: {actualPlayers}/{maxPlayers}";
        btnUnirse.onClick.RemoveAllListeners();
        btnUnirse.onClick.AddListener(UnirseASesion);
        btnUnirse.interactable = actualPlayers < maxPlayers;
    }

    private void UnirseASesion()
    {
        PhotonManager.Instance.JoinSpecificSession(nombreSesion);
    }
}
