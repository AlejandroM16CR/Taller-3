namespace SalaEventos;

public class Bitacora : IObservadorDeReservas
{
    public void ReservaConfirmada(Reserva reserva)
    {
        Console.WriteLine(
            $"[BITACORA] Se confirmó la reserva #{reserva.Id}."
        );
    }
}