using System;
using System.Data;
using System.Data.SqlClient;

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
                    Estado,
                    COUNT(*) AS Cantidad
                FROM Turnos
                WHERE Activo = 1
                  AND Estado IN ('Presente', 'Ausente')
                  AND Fecha BETWEEN @Desde AND @Hasta
                GROUP BY Estado";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta;

            return ds.ObtenerTabla("Asistencia", comando);
        }

        public DataTable getPacientesPorEstado(DateTime desde, DateTime hasta, string estado)
        {
            string consulta = @"
                SELECT
                    P.Dni,
                    P.Apellido,
                    P.Nombre,
                    FORMAT(T.Fecha, 'dd/MM/yyyy') AS Fecha,
                    T.Hora
                FROM Turnos T
                INNER JOIN Pacientes P ON P.IdPaciente = T.IdPaciente
                WHERE T.Activo = 1
                  AND T.Estado = @Estado
                  AND T.Fecha BETWEEN @Desde AND @Hasta
                ORDER BY T.Fecha, T.Hora";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;
            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta;

            return ds.ObtenerTabla("Pacientes" + estado, comando);
        }

        /*
            Este codigo:
            Consulta los turnos activos dentro de un rango de fechas y los agrupa por especialidad,
            calculando la cantidad de turnos y el porcentaje que representa cada una sobre el total. 
            Luego, usa parametros para filtrar las fechas y devolver los resultados en tabla.
         */
        public DataTable getTurnosPorEspecialidad(DateTime desde, DateTime hasta)
        {
            string consulta = @"
        SELECT
            E.Nombre AS Especialidad,
            COUNT(*) AS Cantidad,
            CAST(
                COUNT(*) * 100.0 / SUM(COUNT(*)) OVER()
                AS DECIMAL(5, 2)
            ) AS Porcentaje
        FROM Turnos T
        INNER JOIN Medicos M
            ON T.Legajo = M.Legajo
        INNER JOIN Especialidades E
            ON M.IdEspecialidad = E.IdEspecialidad
        WHERE T.Activo = 1
          AND T.Fecha BETWEEN @Desde AND @Hasta
        GROUP BY E.IdEspecialidad, E.Nombre
        ORDER BY E.Nombre";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Desde", SqlDbType.Date).Value = desde;
            comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta;

            return ds.ObtenerTabla("TurnosPorEspecialidad", comando);
        }
    }
}