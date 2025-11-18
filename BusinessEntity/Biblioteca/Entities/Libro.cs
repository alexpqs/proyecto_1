using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Biblioteca.Entities
{
    public class Libro
    {
        public int IdLibro { get; set; }
        public string Isbn { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public int IdAutor { get; set; }
        public decimal ValorPrestamo { get; set; }
    }
}
