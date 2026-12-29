namespace ServiciosApi.Models;

public class Establecimiento
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Encargado { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Barrio { get; set; } = string.Empty;
    public string Celular { get; set; } = string.Empty;
    public string Nit { get; set; } = string.Empty;

    public DateOnly? VencimientoFumigacion { get; set; }
    public DateOnly? VencimientoTanque { get; set; }
    public DateOnly? VencimientoExtintor { get; set; }
    public DateOnly? VencimientoKit { get; set; }

    public decimal PrecioFumigacion { get; set; }
    public decimal PrecioTanque { get; set; }
    public decimal PrecioExtintor { get; set; }
    public decimal PrecioKit { get; set; }

    public string Observaciones { get; set; } = string.Empty;
}

public record CrearEstablecimientoDto(
    string Nombre,
    string Encargado,
    string Direccion,
    string Barrio,
    string Celular,
    string Nit,
    DateOnly? VencimientoFumigacion,
    DateOnly? VencimientoTanque,
    DateOnly? VencimientoExtintor,
    DateOnly? VencimientoKit,
    decimal PrecioFumigacion,
    decimal PrecioTanque,
    decimal PrecioExtintor,
    decimal PrecioKit,
    string Observaciones
);
