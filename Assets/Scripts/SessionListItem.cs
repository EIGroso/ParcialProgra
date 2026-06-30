using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionListItem : MonoBehaviour
{
    [SerializeField] private TMP_Text textoNombre;
    [SerializeField] private TMP_Text textoJugadores;
    [SerializeField] private Button btnUnirse;

    public void Inicializar(SessionInfo sesion, ServerBrowserUI browser)
    {
        textoNombre.text = sesion.Name;
        textoJugadores.text = $"{sesion.PlayerCount}/{sesion.MaxPlayers}";

        bool disponible = sesion.IsOpen && sesion.PlayerCount < sesion.MaxPlayers;
        btnUnirse.interactable = disponible;
        btnUnirse.onClick.AddListener(() => browser.UnirseDesdeItem(sesion.Name));
    }
}
