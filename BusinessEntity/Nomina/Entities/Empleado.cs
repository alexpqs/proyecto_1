using System;
using System.Collections.Generic;
using System.Text;
using static BusinessEntity.GlobalEnums.GlobalEnums;

namespace BusinessEntity.Nomina.Entities
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public decimal SueldoBase { get; set; }
        // El estado se mapea al enum EmpleadoEstado (A/I)
        public EmpleadoEstado Estado { get; set; }
    }
}
