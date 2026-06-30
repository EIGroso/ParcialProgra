using System;

[Serializable]
public class ServerData
{
    public string nombreServidor;
    public int jugadoresActuales;
    public int jugadoresMaximos;
    public bool esPrivada;
    public bool estaDisponible;

    public ServerData(string nombre, int actuales, int maximos, bool privada, bool disponible)
    {
        nombreServidor = nombre;
        jugadoresActuales = actuales;
        jugadoresMaximos = maximos;
        esPrivada = privada;
        estaDisponible = disponible;
    }
}
