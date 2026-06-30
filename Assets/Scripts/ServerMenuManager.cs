using System.Collections.Generic;
using System.Text;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerMenuManager : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelListaServidores;
    [SerializeField] private GameObject panelCrearPartida;
    [SerializeField] private GameObject panelUnirse;

    [Header("Lista de Servidores")]
    [SerializeField] private Transform contenedorServidores;
    [SerializeField] private GameObject serverItemPrefab;
    [SerializeField] private GameObject sessionEntryPrefab;
    [SerializeField] private TMP_Text textoSinServidores;

    [Header("Crear Partida")]
    [SerializeField] private TMP_InputField inputNombreCrear;
    [SerializeField] private Button btnReducirJugadores;
    [SerializeField] private Button btnAumentarJugadores;
    [SerializeField] private TMP_Text textoContadorJugadores;
    [SerializeField] private Toggle togglePrivada;
    [SerializeField] private TMP_Text textoErrorCrear;
    [SerializeField] private Button btnConfirmarCrear;
    [SerializeField] private Button btnRegresarCrear;
    [SerializeField] private Button btnGenerarNombre;

    [Header("Unirse a Partida")]
    [SerializeField] private TMP_InputField inputNombreUnirse;
    [SerializeField] private TMP_Text textoErrorUnirse;
    [SerializeField] private Button btnConfirmarUnirse;
    [SerializeField] private Button btnRegresarUnirse;

    [Header("Botones Lista")]
    [SerializeField] private Button btnCrearPartida;
    [SerializeField] private Button btnUnirsePartida;
    [SerializeField] private Button btnRegresar;

    [Header("Generador de Nombres")]
    [SerializeField] private string caracteresPermitidos = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyz0123456789";
    [SerializeField] private int longitudNombre = 4;

    private const int jugadoresMinimo = 2;
    private const int jugadoresMaximo = 10;
    private int jugadoresSeleccionados = 1;

    private List<ServerData> servidoresSimulados = new List<ServerData>();

    void Start()
    {
        btnCrearPartida.onClick.AddListener(AbrirPanelCrear);
        btnUnirsePartida.onClick.AddListener(AbrirPanelUnirse);
        btnRegresar.onClick.AddListener(RegresarAlMenuPrincipal);
        btnRegresarCrear.onClick.AddListener(() => MostrarPanel(panelListaServidores));
        btnConfirmarUnirse.onClick.AddListener(ConfirmarUnirsePartida);
        btnRegresarUnirse.onClick.AddListener(() => MostrarPanel(panelListaServidores));
        btnAumentarJugadores.onClick.AddListener(AumentarJugadores);
        btnReducirJugadores.onClick.AddListener(ReducirJugadores);

        textoErrorCrear.gameObject.SetActive(false);
        textoErrorUnirse.gameObject.SetActive(false);

        if (LobbyManager.Instance != null)
            LobbyManager.Instance.OnSessionsUpdated += UpdateSessionListOnCanvas;

        MostrarPanel(panelListaServidores);
        RefrescarListaServidores();
    }

    void OnDestroy()
    {
        if (LobbyManager.Instance != null)
            LobbyManager.Instance.OnSessionsUpdated -= UpdateSessionListOnCanvas;
    }

    void MostrarPanel(GameObject panelObjetivo)
    {
        panelListaServidores.SetActive(panelObjetivo == panelListaServidores);
        panelCrearPartida.SetActive(panelObjetivo == panelCrearPartida);
        panelUnirse.SetActive(panelObjetivo == panelUnirse);
    }

    void RefrescarListaServidores()
    {
        UpdateSessionListOnCanvas(servidoresSimulados);
    }

    public void UpdateSessionListOnCanvas(List<ServerData> sesiones)
    {
        foreach (Transform hijo in contenedorServidores)
            Destroy(hijo.gameObject);

        bool hayServidores = sesiones != null && sesiones.Count > 0;
        textoSinServidores.gameObject.SetActive(!hayServidores);

        if (!hayServidores)
            return;

        foreach (ServerData sesion in sesiones)
        {
            GameObject entryGO = Instantiate(sessionEntryPrefab, contenedorServidores);
            entryGO.GetComponent<SessionEntry>().SetInfo(
                sesion.nombreServidor,
                "Modo: Estándar",
                "Mapa: Desconocido",
                sesion.jugadoresActuales,
                sesion.jugadoresMaximos
            );
        }
    }

    public void UpdateSessionListOnCanvas(List<SessionInfo> sesiones)
    {
        foreach (Transform hijo in contenedorServidores)
            Destroy(hijo.gameObject);

        bool hayServidores = sesiones != null && sesiones.Count > 0;
        textoSinServidores.gameObject.SetActive(!hayServidores);

        if (!hayServidores)
            return;

        foreach (SessionInfo sesion in sesiones)
        {
            string modoJuego = sesion.Properties.TryGetValue("GameMode", out SessionProperty gmProp)
                ? (string)gmProp
                : "Estándar";

            string nombreMapa = sesion.Properties.TryGetValue("MapName", out SessionProperty mnProp)
                ? (string)mnProp
                : "Desconocido";

            GameObject entryGO = Instantiate(sessionEntryPrefab, contenedorServidores);
            entryGO.GetComponent<SessionEntry>().SetInfo(
                sesion.Name,
                modoJuego,
                nombreMapa,
                sesion.PlayerCount,
                sesion.MaxPlayers
            );
        }
    }

    void AbrirPanelCrear()
    {
        inputNombreCrear.text = "";
        togglePrivada.isOn = false;
        jugadoresSeleccionados = jugadoresMinimo;
        ActualizarContadorJugadores();
        textoErrorCrear.gameObject.SetActive(false);
        MostrarPanel(panelCrearPartida);
    }

    void AbrirPanelUnirse()
    {
        inputNombreUnirse.text = "";
        textoErrorUnirse.gameObject.SetActive(false);
        MostrarPanel(panelUnirse);
    }

    void AumentarJugadores()
    {
        if (jugadoresSeleccionados < jugadoresMaximo)
        {
            jugadoresSeleccionados++;
            ActualizarContadorJugadores();
        }
    }

    void ReducirJugadores()
    {
        if (jugadoresSeleccionados > jugadoresMinimo)
        {
            jugadoresSeleccionados--;
            ActualizarContadorJugadores();
        }
    }

    void ActualizarContadorJugadores()
    {
        textoContadorJugadores.text = jugadoresSeleccionados.ToString();
        btnReducirJugadores.interactable = jugadoresSeleccionados > jugadoresMinimo;
        btnAumentarJugadores.interactable = jugadoresSeleccionados < jugadoresMaximo;
    }

    string GenerarNombreAleatorio()
    {
        int longitud = Mathf.Max(4, longitudNombre);
        StringBuilder resultado = new StringBuilder(longitud);
        for (int i = 0; i < longitud; i++)
            resultado.Append(caracteresPermitidos[Random.Range(0, caracteresPermitidos.Length)]);
        return resultado.ToString();
    }

    public void AsignarNombreAleatorioAlInput()
    {
        inputNombreCrear.text = GenerarNombreAleatorio();
        textoErrorCrear.gameObject.SetActive(false);
    }

    public void StartRandomGame(string sessionName, string customLobbyName)
    {
        Debug.Log($"[ServerMenuManager] StartRandomGame -> SessionName: {sessionName}");
        Debug.Log($"[ServerMenuManager] StartRandomGame -> CustomLobbyName: {customLobbyName}");
    }

    public void ConfirmarCrearPartida()
    {
        string nombrePartida = inputNombreCrear.text.Trim();

        if (string.IsNullOrEmpty(nombrePartida))
        {
            MostrarErrorCrear("Falta el nombre del servidor.");
            return;
        }

        if (jugadoresSeleccionados < jugadoresMinimo || jugadoresSeleccionados > jugadoresMaximo)
        {
            MostrarErrorCrear($"La cantidad de jugadores debe estar entre {jugadoresMinimo} y {jugadoresMaximo}.");
            return;
        }

        textoErrorCrear.gameObject.SetActive(false);

        PhotonManager.Instance.StartCustomGame(
            nombrePartida,
            jugadoresSeleccionados,
            togglePrivada.isOn,
            MostrarErrorCrear,
            () =>
            {
                MostrarPanel(panelListaServidores);
                RefrescarListaServidores();
            }
        );
    }

    void ConfirmarUnirsePartida()
    {
        string nombreBuscado = inputNombreUnirse.text.Trim();

        if (string.IsNullOrEmpty(nombreBuscado))
        {
            MostrarErrorUnirse("Ingresa el nombre de la partida.");
            return;
        }

        ServerData servidorEncontrado = servidoresSimulados.Find(
            s => s.nombreServidor.Equals(nombreBuscado, System.StringComparison.OrdinalIgnoreCase)
        );

        if (servidorEncontrado == null)
        {
            MostrarErrorUnirse("No se encuentra la partida.");
            return;
        }

        if (!servidorEncontrado.estaDisponible)
        {
            MostrarErrorUnirse("La partida no está disponible.");
            return;
        }

        Debug.Log($"[ServerMenuManager] Uniéndose a la partida: {servidorEncontrado.nombreServidor}");
        EntrarAServidor(servidorEncontrado);
    }

    public void EntrarAServidor(ServerData servidor)
    {
        Debug.Log($"[ServerMenuManager] Entrando al servidor: {servidor.nombreServidor} ({servidor.jugadoresActuales}/{servidor.jugadoresMaximos})");
        MostrarPanel(panelListaServidores);
    }

    void RegresarAlMenuPrincipal()
    {
        Debug.Log("[ServerMenuManager] Regresando al Menú Principal.");
        FindObjectOfType<MainMenu>()?.VolverAlPanelPrincipal();
        gameObject.SetActive(false);
    }

    void MostrarErrorCrear(string mensaje)
    {
        textoErrorCrear.text = mensaje;
        textoErrorCrear.gameObject.SetActive(true);
    }

    void MostrarErrorUnirse(string mensaje)
    {
        textoErrorUnirse.text = mensaje;
        textoErrorUnirse.gameObject.SetActive(true);
    }
}
