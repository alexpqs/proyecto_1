using System;
using System.Collections.Generic;
using System.Text;
using static BusinessEntity.GlobalEnums.GlobalEnums;

namespace BusinessEntity.Nomina.Views
{
    public class VwNominaEmpleadoMotivo
    {
        public int IdEmpleado { get; set; }
        public string Empleado { get; set; } = string.Empty; // e.nombres || ' ' || e.apellidos
        public int IdMotivo { get; set; }
        public string Motivo { get; set; } = string.Empty;
        // El tipo se mapea al enum MotivoTipo (I/E)
        public MotivoTipo Tipo { get; set; }
        public decimal TotalValor { get; set; }
    }
}
