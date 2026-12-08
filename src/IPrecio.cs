// Taller 3 

namespace SalaEventos;

public interface IPrecio
{
    decimal Calcular();
}

public class PrecioSala : IPrecio
{
    private readonly decimal _montoBase;

    public PrecioSala(Sala sala, int horas)
    {
        _montoBase = sala.TarifaHora * horas;
    }

    public PrecioSala(decimal montoBase)
    {
        _montoBase = montoBase;
    }

    public decimal Calcular()
    {
        return _montoBase;
    }
}