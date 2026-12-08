namespace SalaEventos;

// Clase central del sistema. Hace validación, cálculo de precios, persistencia,
// formato de comprobantes y reportes.
public class GestorReservas
{
    public static List<Cliente> Clientes = new List<Cliente>();
    public static List<Sala> Salas = new List<Sala>();
    public static List<Reserva> Reservas = new List<Reserva>();
    public static int SiguienteId = 1;
    private AgendaDeReservas agenda = new AgendaDeReservas();

    private string archivoReservas = "reservas.csv";
    private string archivoComprobantes = "comprobantes";

    public GestorReservas()
    {
        agenda.Suscribir(new AvisoPorCorreo());
        agenda.Suscribir(new Bitacora());
    }

    public void CargarDatosIniciales()
    {
        Clientes.Add(new Cliente { Id = 1, Nombre = "Ana Vargas", Tipo = "REGULAR", Correo = "ana@correo.cr" });
        Clientes.Add(new Cliente { Id = 2, Nombre = "Constructora del Este", Tipo = "CORPORATIVO", Correo = "info@cde.cr" });
        Clientes.Add(new Cliente { Id = 3, Nombre = "Diego Mora", Tipo = "ESTUDIANTIL", Correo = "diego@correo.cr" });
        Clientes.Add(new Cliente { Id = 4, Nombre = "Hotel La Colina", Tipo = "CORPORATIVO", Correo = "eventos@lacolina.cr" });

        Salas.Add(new Sala { Id = 1, Nombre = "Sala Pequena", Capacidad = 20, TarifaHora = 12000m });
        Salas.Add(new Sala { Id = 2, Nombre = "Sala Mediana", Capacidad = 60, TarifaHora = 28000m });
        Salas.Add(new Sala { Id = 3, Nombre = "Auditorio", Capacidad = 150, TarifaHora = 65000m });
    }

    // Crea la reserva: valida, calcula, guarda en archivo y devuelve el comprobante.
    public string CrearReserva(int clienteId, int salaId, DateTime fecha, int horaInicio, int horas,
                               bool conCatering, bool conProyector, bool conSonido, string formatoComprobante)
    {
        // ---- validaciones ----
        // taller 3
        Cliente cliente = BuscarCliente(clienteId);
        if (cliente == null) { return "ERROR: el cliente no existe"; }

        // taller 3
        Sala sala = BuscarSala(salaId);
        if (sala == null) { return "ERROR: la sala no existe"; }

        if (horas < 1 || horas > 12) { return "ERROR: las horas deben estar entre 1 y 12"; }
        if (horaInicio < 6 || horaInicio > 20) { return "ERROR: hora de inicio fuera del horario"; }
        if (horaInicio + horas > 22) { return "ERROR: la reserva se pasa del cierre"; }
        if (fecha < DateTime.Today) { return "ERROR: no se reserva en el pasado"; }

        for (int i = 0; i < Reservas.Count; i++)
        {
            if (Reservas[i].SalaId == salaId && Reservas[i].Fecha.Date == fecha.Date && Reservas[i].Estado == "CONFIRMADA")
            {
                int finExistente = Reservas[i].HoraInicio + Reservas[i].Horas;
                int finNueva = horaInicio + horas;
                if (horaInicio < finExistente && Reservas[i].HoraInicio < finNueva)
                {
                    return "ERROR: la sala ya esta reservada en ese horario";
                }
            }
        }

        // ---- calculo del precio ----
        decimal subtotal = sala.TarifaHora * horas;

        // taller 3
        subtotal = AplicarDescuentos(subtotal, cliente, sala, horas, fecha);

        // taller 3
        subtotal = CalcularSubtotalConServicios(
            cliente,
            sala,
            horas,
            conCatering,
            conProyector,
            conSonido,
            subtotal);

        // taller 3
        subtotal = AplicarRecargosFecha(subtotal, fecha);

        decimal impuesto = subtotal * 0.13m;
        decimal total = subtotal + impuesto;

        FabricaDeFormatos fabrica = new FabricaDeFormatos();
        IFormatoComprobante formato = fabrica.CrearFormato(formatoComprobante);

        // ---- persistencia ----
        Reserva reserva = new Reserva
        {
            Id = SiguienteId,
            ClienteId = clienteId,
            SalaId = salaId,
            Fecha = fecha,
            HoraInicio = horaInicio,
            Horas = horas,
            ConCatering = conCatering,
            ConProyector = conProyector,
            ConSonido = conSonido,
            Subtotal = Math.Round(subtotal, 2),
            Impuesto = Math.Round(impuesto, 2),
            Total = Math.Round(total, 2),
            Estado = "CONFIRMADA"
        };
        SiguienteId = SiguienteId + 1;
        Reservas.Add(reserva);
        agenda.Confirmar(reserva);

        // ---- comprobante ----
        string comprobante = formato.GenerarComprobante(reserva, cliente, sala);

        // taller 3
        GuardarReservaYComprobante(reserva, formato, comprobante);

        return comprobante;
    }

    public string VistaPrevia(int clienteId, int salaId, string formatoComprobante)
    {
        // taller 3
        Cliente cliente = BuscarCliente(clienteId);
        // taller 3
        Sala sala = BuscarSala(salaId);

        if (cliente == null || sala == null)
        {
            return "ERROR: datos incompletos";
        }

        try
        {
            FabricaDeFormatos fabrica = new FabricaDeFormatos();
            IFormatoComprobante formato = fabrica.CrearFormato(formatoComprobante);
            return formato.GenerarVistaPrevia(cliente, sala);
        }
        catch (ArgumentException)
        {
            return "ERROR: formato de comprobante desconocido";
        }
    }

    public string EnviarComprobante(int reservaId, string formatoComprobante)
    {
        Reserva reserva = null;
        for (int i = 0; i < Reservas.Count; i++)
        {
            if (Reservas[i].Id == reservaId) { reserva = Reservas[i]; }
        }
        if (reserva == null) { return "ERROR: la reserva no existe"; }

        // taller 3
        Cliente cliente = BuscarCliente(reserva.ClienteId);

        string cuerpo;

        try
        {
            FabricaDeFormatos fabrica = new FabricaDeFormatos();
            IFormatoComprobante formato = fabrica.CrearFormato(formatoComprobante);
            cuerpo = formato.GenerarCuerpoCorreo();
        }
        catch (ArgumentException)
        {
            return "ERROR: formato de comprobante desconocido";
        }
        return "Enviado a " + cliente.Correo + ": " + cuerpo;
    }

    public string ReporteDelDia(DateTime fecha, string formatoComprobante)
    {
        decimal totalDia = 0m;
        int cantidad = 0;
        for (int i = 0; i < Reservas.Count; i++)
        {
            if (Reservas[i].Fecha.Date == fecha.Date && Reservas[i].Estado == "CONFIRMADA")
            {
                totalDia = totalDia + Reservas[i].Total;
                cantidad = cantidad + 1;
            }
        }

        switch (formatoComprobante)
        {
            case "TEXTO":
                return "REPORTE " + fecha.ToString("dd/MM/yyyy") + "\nReservas: " + cantidad + "\nTotal: " + totalDia;
            case "HTML":
                return "<h2>Reporte " + fecha.ToString("dd/MM/yyyy") + "</h2><p>Reservas: " + cantidad + "</p><p>Total: " + totalDia + "</p>";
            case "JSON":
                return "{\"fecha\":\"" + fecha.ToString("yyyy-MM-dd") + "\",\"reservas\":" + cantidad + ",\"total\":" + totalDia + "}";
            default:
                return "ERROR: formato de comprobante desconocido";
        }
    }

    public string AnularReserva(int reservaId)
    {
        for (int i = 0; i < Reservas.Count; i++)
        {
            if (Reservas[i].Id == reservaId)
            {
                Reservas[i].Estado = "ANULADA";
                File.AppendAllText(archivoReservas, "ANULACION," + reservaId + Environment.NewLine);
                return "Reserva " + reservaId + " anulada";
            }
        }
        return "ERROR: la reserva no existe";
    }

    // taller 3 - 1: Búsqueda reutilizable de cliente y sala para eliminar código duplicado
    private static Cliente BuscarCliente(int clienteId)
    {
        for (int i = 0; i < Clientes.Count; i++)
        {
            if (Clientes[i].Id == clienteId) { return Clientes[i]; }
        }
        return null;
    }

    // taller 3
    private static Sala BuscarSala(int salaId)
    {
        for (int i = 0; i < Salas.Count; i++)
        {
            if (Salas[i].Id == salaId) { return Salas[i]; }
        }
        return null;
    }

    // taller 3 - 2: Extracción de descuentos anidados a método dedicado
    private static decimal AplicarDescuentos(
        decimal subtotal,
        Cliente cliente,
        Sala sala,
        int horas,
        DateTime fecha)
    {
        if (horas >= 8)
        {
            subtotal -= subtotal * 0.15m;
            if (cliente.Tipo == "CORPORATIVO")
            {
                subtotal -= subtotal * 0.12m;
                if (sala.Capacidad >= 100)
                {
                    subtotal -= subtotal * 0.03m;
                }
                return subtotal;
            }
        }
        else if (horas >= 4)
        {
            subtotal -= subtotal * 0.10m;
            if (cliente.Tipo == "CORPORATIVO")
            {
                subtotal -= subtotal * 0.12m;
                return subtotal;
            }
        }
        else
        {
            if (cliente.Tipo == "CORPORATIVO")
            {
                subtotal -= subtotal * 0.12m;
            }
            return subtotal;
        }

        bool esDiaLaboral = fecha.DayOfWeek != DayOfWeek.Saturday && fecha.DayOfWeek != DayOfWeek.Sunday;
        if (cliente.Tipo == "ESTUDIANTIL" && esDiaLaboral && sala.Capacidad <= 30)
        {
            subtotal -= subtotal * 0.20m;
        }

        return subtotal;
    }

    // taller 3 - 3: Cálculo de servicios adicionales encapsulado con el patrón Decorator
    private static decimal CalcularSubtotalConServicios(
        Cliente cliente,
        Sala sala,
        int horas,
        bool conCatering,
        bool conProyector,
        bool conSonido,
        decimal subtotalBase)
    {
        IPrecio precioConServicios = new PrecioSala(subtotalBase);

        if (conCatering)
        {
            precioConServicios = new ServicioCateringDecorador(precioConServicios, cliente, sala, horas);
        }

        if (conProyector)
        {
            precioConServicios = new ServicioProyectorDecorador(precioConServicios, cliente, sala, horas);
        }

        if (conSonido)
        {
            precioConServicios = new ServicioSonidoDecorador(precioConServicios, cliente, sala, horas);
        }

        return precioConServicios.Calcular();
    }

    // taller 3 - 4: Extracción de recargos por fin de semana y feriados
    private static decimal AplicarRecargosFecha(decimal subtotal, DateTime fecha)
    {
        if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
        {
            subtotal += subtotal * 0.25m;
        }

        bool esFeriado = (fecha.Month == 9 && fecha.Day == 15) ||
                         (fecha.Month == 12 && fecha.Day == 25) ||
                         (fecha.Month == 12 && fecha.Day == 1) ||
                         (fecha.Month == 1 && fecha.Day == 1);

        if (esFeriado)
        {
            subtotal += subtotal * 0.40m;
        }

        return subtotal;
    }

    // taller 3 - 5: Persistencia en CSV y escritura del archivo de comprobante aisladas
    private void GuardarReservaYComprobante(
        Reserva reserva,
        IFormatoComprobante formato,
        string comprobante)
    {
        string linea = reserva.Id + "," + reserva.ClienteId + "," + reserva.SalaId + "," +
                       reserva.Fecha.ToString("yyyy-MM-dd") + "," + reserva.HoraInicio + "," +
                       reserva.Horas + "," + reserva.Total + "," + reserva.Estado;
        File.AppendAllText(archivoReservas, linea + Environment.NewLine);

        if (!Directory.Exists(archivoComprobantes))
        {
            Directory.CreateDirectory(archivoComprobantes);
        }

        File.WriteAllText(
            Path.Combine(archivoComprobantes, "reserva-" + reserva.Id + formato.Extension),
            comprobante);
    }
}
