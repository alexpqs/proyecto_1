using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Nomina.Views
{
    public class VwNominaValorPagar
    {
        public int IdEmpleado { get; set; }
        public string Empleado { get; set; } = string.Empty; // e.nombres || ' ' || e.apellidos
        public string NumeroNomina { get; set; } = string.Empty;
        public DateTime FechaNomina { get; set; }
        public decimal ValorNeto { get; set; }
    }
}
