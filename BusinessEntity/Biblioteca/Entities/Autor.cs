using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.Biblioteca.Entities
{
    public class Autor
    {
        public int IdAutor { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
    }
}
