using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Biblioteca.Entities
{
    public class CabeceraPrestamo
    {
        public int IdPrestamo { get; set; }
        public string NumeroPrestamo { get; set; } = string.Empty;
        public DateTime FechaPrestamo { get; set; }
        public string? Descripcion { get; set; }
    }
}
