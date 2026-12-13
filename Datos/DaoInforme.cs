using System;
using System.Data;

namespace Datos
{
    public class DaoInforme
    {
        
        /*
            Este codigo: 
            Implementa la capa de datos de informe 1. 
            Consulta la base de datos y devuelve la asistencia. 
         */
        private AccesoDatos ds = new AccesoDatos();

        public DataTable getAsistencia(DateTime desde, DateTime hasta)
        {
            string consulta = @"
                SELECT
                    COUNT(*) AS TotalAtendidos,
                    ISNULL(SUM(CASE WHEN Estado = 'Presente' THEN 1 ELSE 0 END), 0) AS Presentes,
                    ISNULL(SUM(CASE WHEN Estado = 'Ausente' THEN 1 ELSE 0 END), 0) AS Ausentes,
                    CAST(SUM(CASE WHEN Estado = 'Presente' THEN 1 ELSE 0 END) * 100.0 / NULLIF(COUNT(*), 0) AS DECIMAL(5, 2)) AS PorcentajePresentes,
                    CAST(SUM(CASE WHEN Estado = 'Ausente' THEN 1 ELSE 0 END) * 100.0 / NULLIF(COUNT(*), 0) AS DECIMAL(5, 2)) AS PorcentajeAusentes
                FROM Turnos
                WHERE Activo = 1
                AND Estado IN ('Presente', 'Ausente')
                AND Fecha BETWEEN '" + desde.ToString("yyyy-MM-dd") + @"'
                AND '" + hasta.ToString("yyyy-MM-dd") + "'";

            return ds.ObtenerTabla("Asistencia", consulta);
        }
    }
}