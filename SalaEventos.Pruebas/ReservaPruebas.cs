// Taller 3  
using System;
using SalaEventos;
using Xunit;

namespace SalaEventos.Pruebas;

public class ReservaPruebas
{
    [Fact]
    public void PrecioSala_ConCeroHoras_RetornaCero()
    {
        Sala sala = new Sala
        {
            Id = 1,
            Nombre = "Sala Conferencias",
            Capacidad = 40,
            TarifaHora = 200m
        };

        IPrecio precio = new PrecioSala(sala, horas: 0);

        Assert.Equal(0m, precio.Calcular());
    }

    [Fact]
    public void CrearReserva_SinServiciosAdicionales_RetornaResultadoNoVacio()
    {
        var gestor = new GestorReservas();
        DateTime fecha = DateTime.Today.AddDays(7);

        string resultado = gestor.CrearReserva(
            1,
            1,
            fecha,
            10,
            2,
            false,
            false,
            false,
            "Reserva prueba sin servicios");

        Assert.False(string.IsNullOrWhiteSpace(resultado));
    }

    [Fact]
    public void CrearReserva_ConTodosLosServicios_RetornaResultadoNoVacio()
    {
        var gestorBase = new GestorReservas();
        var gestorConServicios = new GestorReservas();
        DateTime fecha = DateTime.Today.AddDays(10);

        string resultadoBase = gestorBase.CrearReserva(
            1,
            1,
            fecha,
            10,
            3,
            false,
            false,
            false,
            "Reserva base");

        string resultadoCompleta = gestorConServicios.CrearReserva(
            2,
            2,
            fecha,
            14,
            3,
            true,
            true,
            true,
            "Reserva con todos los servicios");

        Assert.False(string.IsNullOrWhiteSpace(resultadoBase));
        Assert.False(string.IsNullOrWhiteSpace(resultadoCompleta));
    }
}