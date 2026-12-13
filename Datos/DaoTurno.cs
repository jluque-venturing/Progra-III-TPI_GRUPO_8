using System;
using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DaoTurno
    {
        private AccesoDatos ds = new AccesoDatos();

        public DaoTurno()
        {
        }
        public DataTable getTurnosMedico(string legajo)
        {
            string consulta = @"
        SELECT
            T.IdTurno AS idTurno,
            T.Fecha AS fecha,
            T.Hora AS hora,
            T.Estado AS estado,
            T.Observacion AS observacion,
            P.Dni AS dni,
            P.Nombre AS nombre,
            P.Apellido AS apellido
        FROM Turnos T
        INNER JOIN Pacientes P
            ON T.IdPaciente = P.IdPaciente
        WHERE T.Activo = 1
        AND T.Legajo = '" + legajo + @"'";
            return ds.ObtenerTabla("Turnos", consulta);
        }

        public DataTable filtrarPorFechas(string legajo, string desde, string hasta, string estado)
        {
            string consulta = @"
        SELECT
            T.IdTurno AS idTurno,
            T.Fecha AS fecha,
            T.Hora AS hora,
            T.Estado AS estado,
            T.Observacion AS observacion,
            P.Dni AS dni,
            P.Nombre AS nombre,
            P.Apellido AS apellido
        FROM Turnos T
        INNER JOIN Pacientes P
            ON T.IdPaciente = P.IdPaciente
        WHERE T.Activo = 1
        AND T.Legajo = '" + legajo.Replace("'", "''") + "'";

            if (desde != "")
            {
                consulta += " AND T.Fecha >= '" + desde + "'";
            }
            if (hasta != "")
            {
                consulta += " AND T.Fecha <= '" + hasta + "'";
            }
            if (estado != "")
            {
                consulta += " AND T.Estado = '" + estado.Replace("'", "''") + "'";
            }

            return ds.ObtenerTabla("Turnos", consulta);
        }

        public DataTable getHorasOcupadas(string legajo, DateTime fecha)
        {
            string consulta = "SELECT Hora FROM Turnos WHERE Activo = 1 AND Legajo = '"
                + legajo.Replace("'", "''") + "' AND Fecha = '" + fecha.ToString("yyyy-MM-dd") + "'";
            return ds.ObtenerTabla("Turnos", consulta);
        }

        public bool existeTurno (Turno t)
        {
            string consulta = "SELECT IdTurno FROM Turnos WHERE Legajo = '" + t.getLegajo().Replace("'", "''") +
                "' AND Fecha = '" + t.getFecha().ToString("yyyy-MM-dd") + "' AND Hora = '" + t.getHora().ToString("00") + ":00:00'";

            return ds.existe(consulta);
        }

        private string generarIdTurno()
        {
            string consulta = "SELECT ISNULL(MAX(CAST(SUBSTRING(IdTurno, 4, 5) AS INT)), 0) + 1 AS Siguiente FROM Turnos";
            DataTable tabla = ds.ObtenerTabla("Turnos", consulta);
            int siguiente = Convert.ToInt32(tabla.Rows[0]["Siguiente"]);
            return "TUR" + siguiente.ToString("D5");
        }

        private void ArmarParametrosTurnoAgregar(ref SqlCommand comando, Turno t)
        {
            comando.Parameters.AddWithValue("@IdTurno", generarIdTurno());
            comando.Parameters.AddWithValue("@Legajo", t.getLegajo());
            comando.Parameters.AddWithValue("@IdPaciente", t.getIdPaciente());
            comando.Parameters.AddWithValue("@Fecha", t.getFecha());
            comando.Parameters.AddWithValue("@Hora", new TimeSpan(t.getHora(), 0, 0));


        }

        public int agregarTurno(Turno t)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosTurnoAgregar(ref comando, t);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarTurno");
        }

        private void ArmarParametrosAsistencia(ref SqlCommand comando, Turno t)
        {
            comando.Parameters.Add("@IdTurno", SqlDbType.Char, 8).Value = t.getIdTurno();
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = t.getAsistencia();
            comando.Parameters.Add("@Observacion", SqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(t.getObservacion()) ? (object)DBNull.Value : t.getObservacion();
        }

        public int cargarAsistencia(Turno t)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosAsistencia(ref comando, t);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spCargarAsistencia");
        }

        /*
             Este codigo:
         Busca los apellidos de los pacientes o de los medicos. 
         Usa LIKE para las coincidencias parciales. 
         Medico:
         Recupera la especialidad.
         Paciente: 
         Recupera la fecha y la hora del turno.
         Devuelve los nombres de las columnas del GridView.
        */
        public DataTable buscarTurnos(string texto)
        {
            texto = texto.Replace("'", "''");

            string consulta = @"
        SELECT
            T.IdTurno AS IdTurno,
            E.Nombre AS Especialidad,
            M.Apellido + ', ' + M.Nombre AS Medico,
            P.Apellido + ', ' + P.Nombre AS Paciente,
            T.Fecha AS Fecha,
            T.Hora AS Horario
        FROM Turnos T
        INNER JOIN Pacientes P
            ON T.IdPaciente = P.IdPaciente
        INNER JOIN Medicos M
            ON T.Legajo = M.Legajo
        INNER JOIN Especialidades E
            ON M.IdEspecialidad = E.IdEspecialidad
        WHERE T.Activo = 1
        AND (
            P.Apellido LIKE '%" + texto + @"%'
            OR M.Apellido LIKE '%" + texto + @"%'
        )
        ORDER BY T.Fecha, T.Hora";

            return ds.ObtenerTabla("Turnos", consulta);
        }

        public DataTable filtrarTurnos(string texto, string desde, string hasta, string idEspecialidad)
        {
            texto = texto.Replace("'", "''");

            string consulta = @"
        SELECT
            T.IdTurno AS IdTurno,
            E.Nombre AS Especialidad,
            M.Apellido + ', ' + M.Nombre AS Medico,
            P.Apellido + ', ' + P.Nombre AS Paciente,
            T.Fecha AS Fecha,
            T.Hora AS Horario
        FROM Turnos T
        INNER JOIN Pacientes P
            ON T.IdPaciente = P.IdPaciente
        INNER JOIN Medicos M
            ON T.Legajo = M.Legajo
        INNER JOIN Especialidades E
            ON M.IdEspecialidad = E.IdEspecialidad
        WHERE T.Activo = 1
        AND (
            P.Apellido LIKE '%" + texto + @"%'
            OR M.Apellido LIKE '%" + texto + @"%'
        )";

            if (desde != "")
            {
                consulta += " AND T.Fecha >= '" + desde + "'";
            }
            if (hasta != "")
            {
                consulta += " AND T.Fecha <= '" + hasta + "'";
            }
            if (idEspecialidad != "")
            {
                consulta += " AND M.IdEspecialidad = '" + idEspecialidad.Replace("'", "''") + "'";
            }

            consulta += " ORDER BY T.Fecha, T.Hora";

            return ds.ObtenerTabla("Turnos", consulta);
        }
    }
}