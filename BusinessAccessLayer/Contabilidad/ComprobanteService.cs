using BusinessEntity.Contabilidad.Entities;
using BusinessEntity.Contabilidad.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Contabilidad
{
    /// <summary>
    /// Servicio de lógica de negocio para la entidad Comprobante (Cabecera y Detalle).
    /// </summary>
    public class ComprobanteService : IComprobanteService
    {
        // Simulamos la inyección de la DAL

        public CabeceraComprobante InsertComprobanteCompleto(CabeceraComprobante cabecera, List<DetalleComprobante> detalles)
        {
            // Regla de Negocio CRÍTICA: La suma del DEBE debe ser igual a la suma del HABER (Asiento Cuadrado).
            decimal totalDebe = 0;
            decimal totalHaber = 0;

            foreach (var det in detalles)
            {
                totalDebe += det.Debe;
                totalHaber += det.Haber;

                // Regla de Negocio 2: Un detalle no puede tener valor en Debe y Haber al mismo tiempo (restricción de DB).
                if (det.Debe > 0 && det.Haber > 0)
                {
                    throw new ArgumentException($"El detalle para la cuenta {det.IdCuenta} no puede tener valores en DEBE y HABER simultáneamente.");
                }
            }

            if (totalDebe != totalHaber)
            {
                throw new InvalidOperationException($"El comprobante está descuadrado: Debe ({totalDebe}) != Haber ({totalHaber}).");
            }

            // Simulación de Transacción (Guardar Cabecera y Detalles)
            cabecera.IdComprobante = 301;
            return cabecera;
        }

        // --- Reportes ---
        public List<VwContaBalanceGeneral> GetBalanceGeneralReport(DateTime fechaCorte) { /* Simulación */ return new List<VwContaBalanceGeneral>(); }
        public List<VwContaEstadoResultados> GetEstadoResultadosReport(DateTime fechaInicio, DateTime fechaFin) { /* Simulación */ return new List<VwContaEstadoResultados>(); }
    }
}
