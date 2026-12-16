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

        /*
            Este codigo: 
            Recibe las fechas, obtiene la cantidad de turnos por especialidad desde DaoInforme
            y agrega la columna Porcentaje: lo que representa cada especialidad sobre el total.
        */
        public DataTable getTurnosPorEspecialidad(DateTime desde, DateTime hasta)
        {
            DataTable tabla = dao.getTurnosPorEspecialidad(desde, hasta);
            int totalTurnos = SumarCantidades(tabla);
            AgregarColumnaPorcentaje(tabla, totalTurnos);
            return tabla;
        }

        private int SumarCantidades(DataTable tabla)
        {
            int total = 0;
            foreach (DataRow fila in tabla.Rows)
            {
                total += Convert.ToInt32(fila["Cantidad"]);
            }
            return total;
        }

        private void AgregarColumnaPorcentaje(DataTable tabla, int totalTurnos)
        {
            tabla.Columns.Add("Porcentaje", typeof(decimal));/*crea una columna llamada porcentaje, cuyo tipo será decimal*/
            foreach (DataRow fila in tabla.Rows)
            {
                int cantidad = Convert.ToInt32(fila["Cantidad"]);
                fila["Porcentaje"] = CalcularPorcentaje(cantidad, totalTurnos);
            }
        }

        // Devuelve qué porcentaje representa "cantidad" sobre "total", redondeado a 2 decimales.
        private decimal CalcularPorcentaje(int cantidad, int total)
        {
            return Math.Round(cantidad * 100m / total, 2);
        }//Daina es capaz de leer esto :3
    }
}