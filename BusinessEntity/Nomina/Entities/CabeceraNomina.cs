using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Nomina.Entities
{
    public class CabeceraNomina
    {
        public int IdNomina { get; set; }
        public string NumeroNomina { get; set; } = string.Empty;
        public DateTime FechaNomina { get; set; }
        public int IdEmpleado { get; set; }
        public string? Observaciones { get; set; }
    }
}
