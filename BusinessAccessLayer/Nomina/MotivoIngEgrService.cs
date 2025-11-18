using BusinessEntity.Nomina.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Nomina
{/// <summary>
 /// Servicio de lógica de negocio para la entidad Motivo de Ingreso/Egreso.
 /// </summary>
    public class MotivoIngEgrService : IMotivoIngEgrService
    {
        // Simulamos la inyección de la DAL

        public MotivoIngEgr Insert(MotivoIngEgr entity)
        {
            // Regla de Negocio: El código no puede ser "SUEBAS" (Sueldo Base, que es implícito).
            if (entity.Codigo.ToUpper() == "SUEBAS")
            {
                throw new ArgumentException("El código 'SUEBAS' está reservado y no puede ser usado como motivo.");
            }

            // Simulación de llamada a la DAL
            entity.IdMotivo = 5;
            return entity;
        }

        // --- Otros Métodos CRUD ---
        public MotivoIngEgr GetById(int id) { /* Simulación */ return new MotivoIngEgr { IdMotivo = id }; }
        public List<MotivoIngEgr> GetAll() { /* Simulación */ return new List<MotivoIngEgr>(); }
        public void Update(MotivoIngEgr entity) { /* Simulación */ }
        public void Delete(int id) { /* Simulación */ }
    }
}
