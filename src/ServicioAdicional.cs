//Taller 3


namespace SalaEventos;

public abstract class ServicioAdicional : IPrecio
{
    protected readonly IPrecio _precioBase;

    protected ServicioAdicional(IPrecio precioBase)
    {
        _precioBase = precioBase;
    }

    public abstract decimal Calcular();
}

public class ServicioCateringDecorador : ServicioAdicional
{
    private readonly Cliente _cliente;
    private readonly Sala _sala;
    private readonly int _horas;
    private readonly IServicioAdicionalStrategy _estrategia = new ServicioCateringStrategy();

    public ServicioCateringDecorador(IPrecio precioBase, Cliente cliente, Sala sala, int horas)
        : base(precioBase)
    {
        _cliente = cliente;
        _sala = sala;
        _horas = horas;
    }

    public override decimal Calcular()
    {
        return _precioBase.Calcular() + _estrategia.CalcularCosto(_cliente, _sala, _horas);
    }
}

public class ServicioProyectorDecorador : ServicioAdicional
{
    private readonly Cliente _cliente;
    private readonly Sala _sala;
    private readonly int _horas;
    private readonly IServicioAdicionalStrategy _estrategia = new ServicioProyectorStrategy();

    public ServicioProyectorDecorador(IPrecio precioBase, Cliente cliente, Sala sala, int horas)
        : base(precioBase)
    {
        _cliente = cliente;
        _sala = sala;
        _horas = horas;
    }

    public override decimal Calcular()
    {
        return _precioBase.Calcular() + _estrategia.CalcularCosto(_cliente, _sala, _horas);
    }
}

public class ServicioSonidoDecorador : ServicioAdicional
{
    private readonly Cliente _cliente;
    private readonly Sala _sala;
    private readonly int _horas;
    private readonly IServicioAdicionalStrategy _estrategia = new ServicioSonidoStrategy();

    public ServicioSonidoDecorador(IPrecio precioBase, Cliente cliente, Sala sala, int horas)
        : base(precioBase)
    {
        _cliente = cliente;
        _sala = sala;
        _horas = horas;
    }

    public override decimal Calcular()
    {
        return _precioBase.Calcular() + _estrategia.CalcularCosto(_cliente, _sala, _horas);
    }
}