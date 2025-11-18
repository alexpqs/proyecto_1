using BusinessEntity.Contabilidad.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLogicLayer.Contabilidad
{
    /// <summary>
    /// Servicio de lógica de negocio para las entidades TipoCuenta y Cuenta.
    /// </summary>
    public class CuentaService : ICuentaService
    {
        // Simulamos la inyección de la DAL

        // --- CRUD TIPO CUENTA ---
        public TipoCuenta InsertTipoCuenta(TipoCuenta entity)
        {
            // Regla de Negocio: El nombre del tipo de cuenta es único. (Se verificaría con DAL.GetByName)
            entity.IdTipoCuenta = 1;
            return entity;
        }

        public TipoCuenta GetTipoCuentaById(int id) { /* Simulación */ return new TipoCuenta { IdTipoCuenta = id }; }
        public List<TipoCuenta> GetAllTipoCuentas() { /* Simulación */ return new List<TipoCuenta>(); }
        public void UpdateTipoCuenta(TipoCuenta entity) { /* Simulación */ }
        public void DeleteTipoCuenta(int id) { /* Simulación */ }

        // --- CRUD CUENTA ---
        public Cuenta InsertCuenta(Cuenta entity)
        {
            // Regla de Negocio 1: El código de la cuenta debe ser coherente con el TipoCuenta.
            // Asumiendo que el código de cuenta 1.x.x es para Activo, 2.x.x para Pasivo, etc.

            // Obtener el tipo de cuenta para validar (Simulación)
            TipoCuenta tipo = GetTipoCuentaById(entity.IdTipoCuenta);

            char claseEsperada = ((int)tipo.CodigoClase).ToString()[0];

            if (!entity.Codigo.StartsWith(claseEsperada))
            {
                throw new ArgumentException($"El código de cuenta debe iniciar con el dígito de la clase '{claseEsperada}'.");
            }

            // Simulación de llamada a la DAL
            entity.IdCuenta = 10;
            return entity;
        }

        public Cuenta GetCuentaById(int id) { /* Simulación */ return new Cuenta { IdCuenta = id }; }
        public List<Cuenta> GetAllCuentas() { /* Simulación */ return new List<Cuenta>(); }
        public void UpdateCuenta(Cuenta entity) { /* Simulación */ }
        public void DeleteCuenta(int id) { /* Simulación */ }
    }
}
