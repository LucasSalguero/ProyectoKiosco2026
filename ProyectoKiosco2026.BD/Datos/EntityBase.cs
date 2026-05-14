using ProyectoKiosco2026.Shared.ENUM;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoKiosco2026.BD.Datos
{
    public class EntityBase : IEntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El estado de registro es requerido")]
        public EnumEstadoRegistro EstadoRegistro { get; set; } = EnumEstadoRegistro.EnGrabacion;

        public string Observacion { get; set; } = string.Empty;

    }
}
