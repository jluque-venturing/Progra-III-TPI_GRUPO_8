using Datos;
using System;
using System.Data;

namespace Negocio
{
    public class NegocioInforme
    {
        private DaoInforme dao = new DaoInforme();

        
        /*
            Este codigo: 
            Implementa la capa de negocio de informe de asistencia. 
            Su funcion es recibir las fechas del informe y delegarlas
            a la consulta a la capa de datos.
         */
        public DataTable getAsistencia(DateTime desde, DateTime hasta)
        {
            return dao.getAsistencia(desde, hasta);
        }
        public DataTable getPacientesPorEstado(DateTime desde, DateTime hasta, string estado)
        {
            return dao.getPacientesPorEstado(desde, hasta, estado);
        }
    }
}