using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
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
        AND T.Legajo = @Legajo
        ORDER BY T.Fecha, T.Hora";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;

            return ds.ObtenerTabla("Turnos", comando);
        }

        public DataTable filtrarTurnosDelMedico(string legajo, string desde, string hasta, string estado, string texto)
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
        AND T.Legajo = @Legajo";

            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;

            if (desde != "")
            {
                consulta += " AND T.Fecha >= @Desde";
                comando.Parameters.Add("@Desde", SqlDbType.Date).Value = DateTime.Parse(desde, CultureInfo.InvariantCulture);
            }
            if (hasta != "")
            {
                consulta += " AND T.Fecha <= @Hasta";
                comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = DateTime.Parse(hasta, CultureInfo.InvariantCulture);/*lea fechas y números con un formato fijo, sin depender de la configuración regional de la PC*/
            }
            if (estado != "")
            {
                consulta += " AND T.Estado = @Estado";
                comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;
            }
            if (texto != "")
            {
                // Coincide con nombre, apellido, DNI o nombre completo (en ambos órdenes) del paciente.
                consulta += @" AND (P.Nombre LIKE @Texto
                    OR P.Apellido LIKE @Texto
                    OR P.Dni LIKE @Texto
                    OR (P.Nombre + ' ' + P.Apellido) LIKE @Texto
                    OR (P.Apellido + ' ' + P.Nombre) LIKE @Texto)";
                comando.Parameters.Add("@Texto", SqlDbType.VarChar, 200).Value = "%" + texto + "%";
            }

            consulta += " ORDER BY T.Fecha, T.Hora";

            comando.CommandText = consulta;

            return ds.ObtenerTabla("Turnos", comando);
        }

        public DataTable getHorasOcupadas(string legajo, DateTime fecha)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT Hora
                FROM Turnos
                WHERE Activo = 1
                AND Legajo = @Legajo
                AND Fecha = @Fecha");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha;

            return ds.ObtenerTabla("Turnos", comando);
        }

        public bool existeTurno (Turno t)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT IdTurno
                FROM Turnos
                WHERE Legajo = @Legajo
                AND Fecha = @Fecha
                AND Hora = @Hora");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = t.getLegajo();
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = t.getFecha();
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = new TimeSpan(t.getHora(), 0, 0);

            return ds.existe(comando);
        }

        public bool existeTurnoPaciente(string idPaciente, DateTime fecha, int hora)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT IdTurno
                FROM Turnos
                WHERE IdPaciente = @IdPaciente
                AND Fecha = @Fecha
                AND Hora = @Hora");
            comando.Parameters.Add("@IdPaciente", SqlDbType.Char, 8).Value = idPaciente;
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = fecha;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = new TimeSpan(hora, 0, 0);

            return ds.existe(comando);
        }

        private string generarIdTurno()
        {
            string consulta = "SELECT MAX(IdTurno) AS Ultimo FROM Turnos";
            object ultimo = ds.ObtenerTabla("Turnos", consulta).Rows[0]["Ultimo"];

            if (ultimo == DBNull.Value)
            {
                return "TUR00001";
            }

            int numeroUltimo = int.Parse(ultimo.ToString().Substring(3));
            int numeroSiguiente = numeroUltimo + 1;
            return "TUR" + numeroSiguiente.ToString("D5");
        }

        private void ArmarParametrosTurnoAgregar(SqlCommand comando, Turno t)
        {
            comando.Parameters.Add("@IdTurno", SqlDbType.Char, 8).Value = generarIdTurno();
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = t.getLegajo();
            comando.Parameters.Add("@IdPaciente", SqlDbType.Char, 8).Value = t.getIdPaciente();
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = t.getFecha();
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = new TimeSpan(t.getHora(), 0, 0); /*el timespan convierte la hora que recibe en una hora compatible con sql*/
        }

        public int agregarTurno(Turno t)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosTurnoAgregar(comando, t);

            try
            {
                return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarTurno");
            }
            catch (SqlException ex)
            {
                // 2627 / 2601: violación de UNIQUE (médico o paciente, fecha, hora). Se informa por qué "no se agregó".
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    return 0;
                }

                throw; /*Relanza el error y lo atrapa asp.net porque no hay una capa mas arriba*/
            }
        }

        private void ArmarParametrosAsistencia(SqlCommand comando, Turno t)
        {
            comando.Parameters.Add("@IdTurno", SqlDbType.Char, 8).Value = t.getIdTurno();
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = t.getAsistencia();
            comando.Parameters.Add("@Observacion", SqlDbType.VarChar, 500).Value =
                string.IsNullOrWhiteSpace(t.getObservacion()) ? (object)DBNull.Value : t.getObservacion();
        }

        public int cargarAsistencia(Turno t)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosAsistencia(comando, t);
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
            P.Apellido LIKE @Texto
            OR M.Apellido LIKE @Texto
        )
        ORDER BY T.Fecha, T.Hora";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 200).Value = "%" + texto + "%";

            return ds.ObtenerTabla("Turnos", comando);
        }

        public DataTable filtrarTurnosDeTodosLosMedicos(string texto, string desde, string hasta, string idEspecialidad)
        {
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
            P.Nombre LIKE @Texto
            OR P.Apellido LIKE @Texto
            OR P.Dni LIKE @Texto
            OR (P.Nombre + ' ' + P.Apellido) LIKE @Texto
            OR (P.Apellido + ' ' + P.Nombre) LIKE @Texto
            OR M.Nombre LIKE @Texto
            OR M.Apellido LIKE @Texto
            OR (M.Nombre + ' ' + M.Apellido) LIKE @Texto
            OR (M.Apellido + ' ' + M.Nombre) LIKE @Texto
        )";

            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 200).Value = "%" + texto + "%";

            if (desde != "")
            {
                consulta += " AND T.Fecha >= @Desde";
                comando.Parameters.Add("@Desde", SqlDbType.Date).Value = DateTime.Parse(desde, CultureInfo.InvariantCulture);
            }
            if (hasta != "")
            {
                consulta += " AND T.Fecha <= @Hasta";
                comando.Parameters.Add("@Hasta", SqlDbType.Date).Value = DateTime.Parse(hasta, CultureInfo.InvariantCulture);
            }
            if (idEspecialidad != "")
            {
                consulta += " AND M.IdEspecialidad = @IdEspecialidad";
                comando.Parameters.Add("@IdEspecialidad", SqlDbType.Char, 8).Value = idEspecialidad;
            }

            consulta += " ORDER BY T.Fecha, T.Hora";

            comando.CommandText = consulta;

            return ds.ObtenerTabla("Turnos", comando);
        }
    }//Daina es capaz de leer esto :3
}