using System.Collections.Generic;
using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ServerBrowserUI : MonoBehaviour
{
    [Header("Panel Lista de Servidores")]
    [SerializeField] private GameObject panelServidores;
    [SerializeField] private Transform contenedorSesiones;
    [SerializeField] private GameObject sessionItemPrefab;
    [SerializeField] private GameObject mensajeSinServidores;
    [SerializeField] private Button btnCrearPartida;
    [SerializeField] private Button btnUnirsePartida;
    [SerializeField] private Button btnRegresar;

    [Header("Panel Crear Partida")]
    [SerializeField] private GameObject panelCrearPartida;
    [SerializeField] private TMP_InputField inputNombreCrear;
    [SerializeField] private TMP_InputField inputMaxJugadores;
    [SerializeField] private Toggle togglePrivada;
    [SerializeField] private TMP_Text textoErrorCrear;
    [SerializeField] private Button btnConfirmarCrear;
    [SerializeField] private Button btnRegresarCrear;

    [Header("Panel Unirse a Partida")]
    [SerializeField] private GameObject panelUnirse;
    [SerializeField] private TMP_InputField inputNombreUnirse;
    [SerializeField] private TMP_Text textoErrorUnirse;
    [SerializeField] private Button btnConfirmarUnirse;
    [SerializeField] private Button btnRegresarUnirse;

    [Header("Cargando")]
    [SerializeField] private GameObject panelCargando;

    void Start()
    {
        btnCrearPartida.onClick.AddListener(AbrirCrearPartida);
        btnUnirsePartida.onClick.AddListener(() => AbrirUnirse());
        btnRegresar.onClick.AddListener(Regresar);
        btnConfirmarCrear.onClick.AddListener(ConfirmarCrear);
        btnRegresarCrear.onClick.AddListener(() => MostrarPanel(panelServidores));
        btnConfirmarUnirse.onClick.AddListener(ConfirmarUnirse);
        btnRegresarUnirse.onClick.AddListener(() => MostrarPanel(panelServidores));

        textoErrorCrear.gameObject.SetActive(false);
        textoErrorUnirse.gameObject.SetActive(false);
        if (panelCargando) panelCargando.SetActive(false);
    }

    void OnEnable()
    {
        if (LobbyManager.Instance != null)
        {
            LobbyManager.Instance.OnSessionsUpdated += ActualizarLista;
            ActualizarLista(LobbyManager.Instance.GetCachedSessions());
        }
        MostrarPanel(panelServidores);
    }

    void OnDisable()
    {
        if (LobbyManager.Instance != null)
            LobbyManager.Instance.OnSessionsUpdated -= ActualizarLista;
    }

    void MostrarPanel(GameObject panel)
    {
        panelServidores.SetActive(panel == panelServidores);
        panelCrearPartida.SetActive(panel == panelCrearPartida);
        panelUnirse.SetActive(panel == panelUnirse);
    }

    void AbrirCrearPartida()
    {
        inputNombreCrear.text = "";
        inputMaxJugadores.text = "";
        togglePrivada.isOn = false;
        textoErrorCrear.gameObject.SetActive(false);
        MostrarPanel(panelCrearPartida);
    }

    void AbrirUnirse(string nombreInicial = "")
    {
        inputNombreUnirse.text = nombreInicial;
        textoErrorUnirse.gameObject.SetActive(false);
        MostrarPanel(panelUnirse);
    }

    public void UnirseDesdeItem(string nombreSesion)
    {
        AbrirUnirse(nombreSesion);
    }

    async void ConfirmarCrear()
    {
        string nombre = inputNombreCrear.text.Trim();
        string maxJStr = inputMaxJugadores.text.Trim();

        if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(maxJStr))
        {
            MostrarErrorCrear("Datos faltantes o incompletos.");
            return;
        }

        if (!int.TryParse(maxJStr, out int maxJ) || maxJ < 2 || maxJ > 16)
        {
            MostrarErrorCrear("Número de jugadores inválido (2-16).");
            return;
        }

        SetCargando(true);
        var result = await LobbyManager.Instance.CreateSession(nombre, maxJ, togglePrivada.isOn);

        if (this == null) return; // escena cambió durante el await

        SetCargando(false);

        if (!result.Ok)
            MostrarErrorCrear("No se pudo crear la partida. Intenta de nuevo.");
    }

    async void ConfirmarUnirse()
    {
        string nombre = inputNombreUnirse.text.Trim();

        if (string.IsNullOrEmpty(nombre))
        {
            MostrarErrorUnirse("Ingresa el nombre de la partida.");
            return;
        }

        SetCargando(true);
        var result = await LobbyManager.Instance.JoinSession(nombre);

        if (this == null) return;

        SetCargando(false);

        if (!result.Ok)
            MostrarErrorUnirse("No se encuentra la partida.");
    }

    void ActualizarLista(List<SessionInfo> sesiones)
    {
        foreach (Transform child in contenedorSesiones)
            Destroy(child.gameObject);

        bool haySesiones = sesiones != null && sesiones.Count > 0;
        mensajeSinServidores.SetActive(!haySesiones);

        if (sesiones == null) return;

        foreach (var sesion in sesiones)
        {
            var item = Instantiate(sessionItemPrefab, contenedorSesiones);
            item.GetComponent<SessionListItem>().Inicializar(sesion, this);
        }
    }

    void Regresar()
    {
        _ = LobbyManager.Instance?.Disconnect();
        FindObjectOfType<MainMenu>()?.VolverAlPanelPrincipal();
    }

    void MostrarErrorCrear(string msg)
    {
        textoErrorCrear.text = msg;
        textoErrorCrear.gameObject.SetActive(true);
    }

    void MostrarErrorUnirse(string msg)
    {
        textoErrorUnirse.text = msg;
        textoErrorUnirse.gameObject.SetActive(true);
    }

    void SetCargando(bool activo)
    {
        if (panelCargando) panelCargando.SetActive(activo);
        btnConfirmarCrear.interactable = !activo;
        btnConfirmarUnirse.interactable = !activo;
    }
}
