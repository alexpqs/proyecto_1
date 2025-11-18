using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Contabilidad.Entities
{
    public class Cuenta
    {
        public int IdCuenta { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int IdTipoCuenta { get; set; }
    }
}
