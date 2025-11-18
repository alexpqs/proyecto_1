using BusinessEntity.Biblioteca.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Biblioteca
{
    /// <summary>
    /// Servicio de lógica de negocio para la entidad Autor.
    /// </summary>
    public class AutorService : IAutorService
    {
        // Simulamos la inyección de la Capa de Acceso a Datos (DAL)
        // private readonly IAutorDAL _autorDal;

        public Autor Insert(Autor entity)
        {
            // Validación de Negocio
            if (string.IsNullOrEmpty(entity.Nombres) || string.IsNullOrEmpty(entity.Apellidos))
            {
                throw new ArgumentException("Los nombres y apellidos del autor son obligatorios.");
            }
            if (entity.Codigo.Length > 10)
            {
                throw new ArgumentException("El código del autor no debe exceder los 10 caracteres.");
            }

            // Simulación de llamada a la DAL
            // return _autorDal.Insert(entity);
            entity.IdAutor = 1; // ID simulado
            return entity;
        }

        // --- Otros Métodos CRUD ---
        public Autor GetById(int id) { /* Simulación */ return new Autor { IdAutor = id }; }
        public List<Autor> GetAll() { /* Simulación */ return new List<Autor>(); }
        public void Update(Autor entity) { /* Simulación */ }
        public void Delete(int id) { /* Simulación */ }
    }
}
