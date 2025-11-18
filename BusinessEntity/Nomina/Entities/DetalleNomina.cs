using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Nomina.Entities
{
    public class DetalleNomina
    {
        public int IdDetalle { get; set; }
        public int IdNomina { get; set; }
        public int IdMotivo { get; set; }
        public decimal Valor { get; set; }
    }
}
