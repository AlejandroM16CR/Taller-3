

namespace SalaEventos;

public class ComprobanteJSON : IFormatoComprobante
{
    public string Extension => ".json";

    public string GenerarComprobante(
        Reserva reserva, Cliente cliente, Sala sala)
    {
        return "{\"id\":" + reserva.Id +
               ",\"cliente\":\"" + cliente.Nombre +
               "\",\"sala\":\"" + sala.Nombre +
               "\",\"total\":" + reserva.Total + "}";
    }

    public string GenerarVistaPrevia(Cliente cliente, Sala sala)
    {
        return "{\"cliente\":\"" + cliente.Nombre +
               "\",\"sala\":\"" + sala.Nombre + "\"}";
    }

    public string GenerarCuerpoCorreo()
    {
        return "{\"mensaje\":\"Adjunto su comprobante\"}";
    }
}
