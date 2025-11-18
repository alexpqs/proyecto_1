using BusinessEntity.Biblioteca.Entities;
using BusinessEntity.Biblioteca.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Biblioteca
{
    /// <summary>
    /// Servicio de lógica de negocio para la entidad Préstamo (Cabecera y Detalle).
    /// Contiene la lógica transaccional para crear un préstamo completo.
    /// </summary>
    public class PrestamoService : IPrestamoService
    {
        // Simulamos la inyección de la DAL para Cabecera y Detalle

        public CabeceraPrestamo InsertPrestamoCompleto(CabeceraPrestamo cabecera, List<DetallePrestamo> detalles)
        {
            // Regla de Negocio 1: El préstamo debe tener al menos un detalle.
            if (detalles == null || detalles.Count == 0)
            {
                throw new ArgumentException("Un préstamo debe contener al menos un libro (detalle).");
            }

            // Regla de Negocio 2: Validar que las cantidades sean positivas y fechas válidas.
            foreach (var det in detalles)
            {
                if (det.Cantidad <= 0)
                    throw new ArgumentException("La cantidad de libros prestados debe ser positiva.");
                if (det.FechaEntrega <= cabecera.FechaPrestamo)
                    throw new ArgumentException("La fecha de entrega debe ser posterior a la fecha de préstamo.");
            }

            // Simulación de Transacción (Guardar Cabecera y luego Detalles)
            // 1. Iniciar transacción
            // 2. Guardar cabecera (DAL.InsertCabecera(cabecera))
            // 3. Obtener el ID generado (cabecera.IdPrestamo = X)
            // 4. Guardar cada detalle con el nuevo IdPrestamo
            // 5. Commit de la transacción

            cabecera.IdPrestamo = 101; // ID simulado
            return cabecera;
        }

        // --- Métodos de Lectura y Reporte ---
        public CabeceraPrestamo GetCabeceraById(int id) { /* Simulación */ return new CabeceraPrestamo { IdPrestamo = id }; }
        public List<DetallePrestamo> GetDetallesByPrestamoId(int idPrestamo) { /* Simulación */ return new List<DetallePrestamo>(); }
        public List<VwLibrosPorDia> GetLibrosPorDiaReport(DateTime fechaInicio, DateTime fechaFin) { /* Simulación */ return new List<VwLibrosPorDia>(); }
    }
}
