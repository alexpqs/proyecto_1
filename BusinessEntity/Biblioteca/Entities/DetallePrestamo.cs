using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Biblioteca.Entities
{
    public class DetallePrestamo
    {
        public int IdDetalle { get; set; }
        public int IdPrestamo { get; set; }
        public int IdLibro { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaEntrega { get; set; }
    }
}
