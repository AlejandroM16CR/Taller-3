// Taller 3
using SalaEventos;
using Xunit;

namespace SalaEventos.Pruebas;

public class DecoratorPruebas
{
    private static Cliente CrearCliente(string tipo = "REGULAR") =>
        new Cliente
        {
            Id = 1,
            Nombre = "Cliente Prueba",
            Correo = "prueba@correo.com",
            Tipo = tipo
        };

    private static Sala CrearSala(decimal tarifaHora = 100m, int capacidad = 50) =>
        new Sala
        {
            Id = 1,
            Nombre = "Sala Principal",
            Capacidad = capacidad,
            TarifaHora = tarifaHora
        };

    [Fact]
    public void PrecioSala_SinDecoradores_RetornaTarifaPorHoras()
    {
        Sala sala = CrearSala(tarifaHora: 150m);
        IPrecio precio = new PrecioSala(sala, horas: 3);

        decimal resultado = precio.Calcular();

        Assert.Equal(450m, resultado);
    }

    [Fact]
    public void ServicioCateringDecorador_EnvuelvePrecio_SumaCostoCatering()
    {
        Cliente cliente = CrearCliente("REGULAR");
        Sala sala = CrearSala(tarifaHora: 100m, capacidad: 20);
        int horas = 2;

        IPrecio basePrecio = new PrecioSala(sala, horas);
        IServicioAdicionalStrategy estrategia = new ServicioCateringStrategy();
        decimal esperado = basePrecio.Calcular() + estrategia.CalcularCosto(cliente, sala, horas);

        IPrecio decorado = new ServicioCateringDecorador(basePrecio, cliente, sala, horas);

        Assert.Equal(esperado, decorado.Calcular());
    }

    [Fact]
    public void ServicioProyectorDecorador_EnvuelvePrecio_SumaCostoProyector()
    {
        Cliente cliente = CrearCliente("REGULAR");
        Sala sala = CrearSala(tarifaHora: 100m, capacidad: 20);
        int horas = 3;

        IPrecio basePrecio = new PrecioSala(sala, horas);
        IServicioAdicionalStrategy estrategia = new ServicioProyectorStrategy();
        decimal esperado = basePrecio.Calcular() + estrategia.CalcularCosto(cliente, sala, horas);

        IPrecio decorado = new ServicioProyectorDecorador(basePrecio, cliente, sala, horas);

        Assert.Equal(esperado, decorado.Calcular());
    }

    [Fact]
    public void ServicioSonidoDecorador_EnvuelvePrecio_SumaCostoSonido()
    {
        Cliente cliente = CrearCliente("REGULAR");
        Sala sala = CrearSala(tarifaHora: 100m, capacidad: 20);
        int horas = 2;

        IPrecio basePrecio = new PrecioSala(sala, horas);
        IServicioAdicionalStrategy estrategia = new ServicioSonidoStrategy();
        decimal esperado = basePrecio.Calcular() + estrategia.CalcularCosto(cliente, sala, horas);

        IPrecio decorado = new ServicioSonidoDecorador(basePrecio, cliente, sala, horas);

        Assert.Equal(esperado, decorado.Calcular());
    }

    [Fact]
    public void VariosDecoradoresEncadenados_CateringProyectorYSonido_SumanTodosLosServicios()
    {
        Cliente cliente = CrearCliente("CORPORATIVO");
        Sala sala = CrearSala(tarifaHora: 120m, capacidad: 60);
        int horas = 4;

        IPrecio precio = new PrecioSala(sala, horas);
        precio = new ServicioCateringDecorador(precio, cliente, sala, horas);
        precio = new ServicioProyectorDecorador(precio, cliente, sala, horas);
        precio = new ServicioSonidoDecorador(precio, cliente, sala, horas);

        decimal esperado =
            (sala.TarifaHora * horas)
            + new ServicioCateringStrategy().CalcularCosto(cliente, sala, horas)
            + new ServicioProyectorStrategy().CalcularCosto(cliente, sala, horas)
            + new ServicioSonidoStrategy().CalcularCosto(cliente, sala, horas);

        Assert.Equal(esperado, precio.Calcular());
    }
}