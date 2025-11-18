using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Contabilidad.Entities
{
        public class CabeceraComprobante
    {
        public int IdComprobante { get; set; }
        public string NumeroComp { get; set; } = string.Empty;
        public DateTime FechaComp { get; set; }
        public string? Observaciones { get; set; }
    }
}
