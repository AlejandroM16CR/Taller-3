namespace SalaEventos;

public class AgendaDeReservas
{
    private List<IObservadorDeReservas> _observadores = new List<IObservadorDeReservas>();

    public void Suscribir(IObservadorDeReservas observador)
    {
        _observadores.Add(observador);
    }

    public void Desuscribir(IObservadorDeReservas observador)
    {
        _observadores.Remove(observador);
    }

    public void Confirmar(Reserva reserva)
    {
        foreach (var observador in _observadores)
        {
            observador.ReservaConfirmada(reserva);
        }
    }
}