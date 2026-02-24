namespace Silogik.MAPS.Domain.Entities;

public class SolicitudPrestamo
{
    public int SolicitudPrestamoId { get; set; }
    public int UserIdSolicitante { get; set; }
    public int? UserIdDecididoPor { get; set; }
    public int PlazoMeses { get; set; }
    public decimal Monto { get; set; }
    public EstadoSolicitudEnum Estado { get; set; }
    public DateTime FechaSolicitud { get; set; }
    public DateTime? FechaDecision { get; set; }
    public string? MotivoRechazo { get; set; }
}