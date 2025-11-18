using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Biblioteca.Views
{
    public class VwLibrosAutores
    {
        public int IdAutor { get; set; }
        public string Autor { get; set; } = string.Empty; // a.nombres || ' ' || a.apellidos
        public int IdLibro { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int NumeroPrestamos { get; set; }
        public int TotalEjemplaresPrestados { get; set; }
    }
}
