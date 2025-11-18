using BusinessEntity.Nomina.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Nomina
{
    /// <summary>
    /// Servicio de lógica de negocio para la entidad Empleado.
    /// </summary>
    public class EmpleadoService : IEmpleadoService
    {
        // Simulamos la inyección de la DAL

        public Empleado Insert(Empleado entity)
        {
            // Regla de Negocio 1: Validación de Cédula (longitud y formato)
            if (string.IsNullOrEmpty(entity.Cedula) || entity.Cedula.Length != 10)
            {
                throw new ArgumentException("La cédula debe tener exactamente 10 caracteres.");
            }
            // Regla de Negocio 2: Sueldo Base debe ser razonable
            if (entity.SueldoBase < 500.00M)
            {
                throw new ArgumentException("El sueldo base mínimo permitido es 500.00.");
            }

            // Simulación de llamada a la DAL
            entity.IdEmpleado = 10;
            return entity;
        }

        public void ChangeEstado(int idEmpleado, EmpleadoEstado nuevoEstado)
        {
            // Lógica de Negocio: No permitir cambiar a inactivo si tiene una nómina en proceso.
            // if (_nominaDal.HasPendingNomina(idEmpleado)) { throw new InvalidOperationException("..."); }

            // Simulación de llamada a la DAL.UpdateEstado(idEmpleado, nuevoEstado);
        }

        // --- Otros Métodos CRUD ---
        public Empleado GetById(int id) { /* Simulación */ return new Empleado { IdEmpleado = id }; }
        public List<Empleado> GetAll() { /* Simulación */ return new List<Empleado>(); }
        public void Update(Empleado entity) { /* Simulación */ }
        public void Delete(int id) { /* Simulación */ }
        public Empleado GetByCedula(string cedula) { /* Simulación */ return new Empleado { Cedula = cedula }; }
    }
}
