
namespace SalaEventos;

public class ComprobanteDeTexto : IFormatoComprobante
{
    public string Extension => ".txt";

    public string GenerarComprobante(Reserva reserva,  Cliente cliente,Sala sala)
    {
        return "COMPROBANTE DE RESERVA #" + reserva.Id + "\n" +
               "Cliente: " + cliente.Nombre + "\n" +
               "Sala: " + sala.Nombre + "\n" +
               "Fecha: " + reserva.Fecha.ToString("dd/MM/yyyy") +
               " de " + reserva.HoraInicio + ":00 por " +
               reserva.Horas + " horas\n" +
               "Subtotal: " + reserva.Subtotal + "\n" +
               "Impuesto: " + reserva.Impuesto + "\n" +
               "TOTAL: " + reserva.Total;
    }


    public string GenerarVistaPrevia(Cliente cliente, Sala sala)
    {
    return "VISTA PREVIA\n" +
           "Cliente: " + cliente.Nombre + "\n" +
           "Sala: " + sala.Nombre;
    }

    public string GenerarCuerpoCorreo()
    {
    return "Adjunto su comprobante en texto plano.";
    }

}
