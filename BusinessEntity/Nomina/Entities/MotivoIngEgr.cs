using System;
using System.Collections.Generic;
using System.Text;
using static BusinessEntity.GlobalEnums.GlobalEnums;

namespace BusinessEntity.Nomina.Entities
{
    public class MotivoIngEgr
    {
        public int IdMotivo { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        // El tipo se mapea al enum MotivoTipo (I/E)
        public MotivoTipo Tipo { get; set; }
        public string? Descripcion { get; set; }
    }
}
