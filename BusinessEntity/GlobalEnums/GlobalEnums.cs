using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessEntity.GlobalEnums
{
    internal class GlobalEnums
    {
        /// <summary>
        /// Tipos de Cuenta Contable según la clasificación del Plan de Cuentas.
        /// 1=Activo, 2=Pasivo, 3=Capital/Patrimonio, 4=Ingreso, 5=Egreso.
        /// Corresponde al campo 'codigo_clase' de TIPO_CUENTA.
        /// </summary>
        public enum ClaseCuenta
        {
            Activo = 1,
            Pasivo = 2,
            Patrimonio = 3,
            Ingreso = 4,
            Egreso = 5
        }

        /// <summary>
        /// Tipo de Motivo de Nómina (Ingreso o Egreso).
        /// I=Ingreso, E=Egreso.
        /// Corresponde al campo 'tipo' de MOTIVO_ING_EGR.
        /// </summary>
        public enum MotivoTipo
        {
            Ingreso = 'I',
            Egreso = 'E'
        }

        /// <summary>
        /// Estado del Empleado.
        /// A=Activo, I=Inactivo.
        /// Corresponde al campo 'estado' de EMPLEADO.
        /// </summary>
        public enum EmpleadoEstado
        {
            Activo = 'A',
            Inactivo = 'I'
        }
    }
}
