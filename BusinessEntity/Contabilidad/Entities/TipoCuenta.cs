using System;
using System.Collections.Generic;
using System.Text;
using static BusinessEntity.GlobalEnums.GlobalEnums;

namespace BusinessEntity.Contabilidad.Entities
{
    public class TipoCuenta
    {
        public int IdTipoCuenta { get; set; }
        // El código de clase se mapea al enum ClaseCuenta (1-5)
        public ClaseCuenta CodigoClase { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

}
