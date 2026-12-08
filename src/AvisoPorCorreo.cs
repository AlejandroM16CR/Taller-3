namespace SalaEventos;

public class AvisoPorCorreo : IObservadorDeReservas
{
    public void ReservaConfirmada(Reserva reserva)
    {
        Console.WriteLine(
            $"[CORREO] Reserva #{reserva.Id} confirmada."
        );
    }
}