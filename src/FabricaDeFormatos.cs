
namespace SalaEventos;

public class FabricaDeFormatos
{
    public IFormatoComprobante CrearFormato(string tipo)
    {
        return tipo.ToUpper().Trim() switch
        {
            "TEXTO" => new ComprobanteDeTexto(),
            "HTML" => new ComprobanteHTML(),
            "JSON" => new ComprobanteJSON(),

            _ => throw new ArgumentException(
                "ERROR: formato de comprobante desconocido"
            )
        };
    }
}
