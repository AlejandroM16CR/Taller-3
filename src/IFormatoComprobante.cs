namespace SalaEventos;


public interface IFormatoComprobante
{
    string Extension { get; }

    string GenerarComprobante(Reserva reserva, Cliente cliente, Sala sala);

    string GenerarVistaPrevia(Cliente cliente, Sala sala);

    string GenerarCuerpoCorreo();
}