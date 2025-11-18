using System;
using System.Collections.Generic;
using System.Text;
using static BusinessEntity.GlobalEnums.GlobalEnums;

namespace BusinessEntity.Contabilidad.Views
{
    public class VwContaBalanceGeneral
    {
        // El código de clase se mapea al enum ClaseCuenta (1-3)
        public ClaseCuenta CodigoClase { get; set; }
        public string TipoCuenta { get; set; } = string.Empty; // Nombre de la clase (Activo, Pasivo, etc.)
        public string Cuenta { get; set; } = string.Empty; // c.codigo
        public string NombreCuenta { get; set; } = string.Empty;
        public decimal Saldo { get; set; } // SUM(d.debe - d.haber)
    }
}
