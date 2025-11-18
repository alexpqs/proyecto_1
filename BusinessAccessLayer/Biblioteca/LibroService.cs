using BusinessEntity.Biblioteca.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Biblioteca
{
    /// <summary>
    /// Servicio de lógica de negocio para la entidad Libro.
    /// </summary>
    public class LibroService : ILibroService
    {
        // Simulamos la inyección de la Capa de Acceso a Datos (DAL)
        // private readonly ILibroDAL _libroDal;

        public Libro Insert(Libro entity)
        {
            // Validación de Negocio
            if (entity.ValorPrestamo <= 0)
            {
                throw new ArgumentException("El valor del préstamo debe ser positivo.");
            }
            if (string.IsNullOrEmpty(entity.Isbn) || entity.Isbn.Length < 10)
            {
                throw new ArgumentException("El ISBN es obligatorio y debe tener al menos 10 caracteres.");
            }

            // Simulación de llamada a la DAL
            // return _libroDal.Insert(entity);
            entity.IdLibro = 1; // ID simulado
            return entity;
        }

        // --- Otros Métodos CRUD ---
        public Libro GetById(int id) { /* Simulación */ return new Libro { IdLibro = id }; }
        public List<Libro> GetAll() { /* Simulación */ return new List<Libro>(); }
        public void Update(Libro entity) { /* Simulación */ }
        public void Delete(int id) { /* Simulación */ }
    }
}
