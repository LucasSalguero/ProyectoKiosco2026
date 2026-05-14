using ProyectoKiosco2026.Shared.ENUM;

namespace ProyectoKiosco2026.BD.Datos
{
    public interface IEntityBase
    {
        EnumEstadoRegistro EstadoRegistro { get; set; }
        int Id { get; set; }
        string Observacion { get; set; }
    }
}