using BusinessEntity.Biblioteca.Entities;
using BusinessEntity.Biblioteca.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessAccessLayer.Interfaces
{
    /// <summary>
    /// Interfaz base genérica para definir las operaciones CRUD (Crear, Leer, Actualizar, Eliminar).
    /// T representa la entidad de negocio (e.g., Autor, Libro, Empleado).
    /// </summary>
    /// <typeparam name="T">Tipo de la entidad de negocio.</typeparam>
    public interface IBaseService<T> where T : class
    {
        /// <summary>
        /// Obtiene una entidad por su identificador único.
        /// </summary>
        T GetById(int id);

        /// <summary>
        /// Obtiene todos los registros de la entidad.
        /// </summary>
        List<T> GetAll();

        /// <summary>
        /// Inserta una nueva entidad en el origen de datos.
        /// </summary>
        /// <returns>La entidad insertada (con su ID generado).</returns>
        T Insert(T entity);

        /// <summary>
        /// Actualiza una entidad existente.
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Elimina una entidad por su identificador.
        /// </summary>
        void Delete(int id);
    }
   
}
