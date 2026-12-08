using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DaoMedico
    {
        private AccesoDatos ds = new AccesoDatos();

        public DataTable buscarMedicos(string filtro)
        {
            string consulta = @"
        SELECT
            M.Legajo AS legajo,
            M.Dni AS dni,
            M.Nombre AS nombre,
            M.Apellido AS apellido,
            M.Sexo AS sexo,
            M.Nacionalidad AS nacionalidad,
            M.FechaNacimiento AS fechaNacimiento,
            M.Direccion AS direccion,
            M.Email AS email,
            M.Telefono AS telefono,
            ESP.Nombre AS especialidad,
            L.Nombre AS localidad,
            PR.Nombre AS provincia
        FROM Medicos M
        INNER JOIN Especialidades ESP
            ON M.IdEspecialidad = ESP.IdEspecialidad
        INNER JOIN Localidades L
            ON M.IdLocalidad = L.IdLocalidad
        INNER JOIN Provincias PR
            ON L.IdProvincia = PR.IdProvincia
        WHERE M.Activo = 1
        AND (
            M.Nombre LIKE '%" + filtro.Replace("'", "''") + @"%'
            OR M.Apellido LIKE '%" + filtro.Replace("'", "''") + @"%'
            OR M.Legajo LIKE '%" + filtro.Replace("'", "''") + @"%'
        )";

            return ds.ObtenerTabla("Medicos", consulta);
        }

        public DataTable getTablaMedicos()
        {
            string consulta = @"
                SELECT
                    M.Legajo AS legajo,
                    M.Dni AS dni,
                    M.Nombre AS nombre,
                    M.Apellido AS apellido,
                    M.Sexo AS sexo,
                    M.Nacionalidad AS nacionalidad,
                    M.FechaNacimiento AS fechaNacimiento,
                    M.Direccion AS direccion,
                    M.Email AS email,
                    M.Telefono AS telefono,
                    ESP.Nombre AS especialidad,
                    L.Nombre AS localidad,
                    PR.Nombre AS provincia
                FROM Medicos M
                INNER JOIN Especialidades ESP
                    ON M.IdEspecialidad = ESP.IdEspecialidad
                INNER JOIN Localidades L
                    ON M.IdLocalidad = L.IdLocalidad
                INNER JOIN Provincias PR
                    ON L.IdProvincia = PR.IdProvincia
                WHERE M.Activo = 1";

            return ds.ObtenerTabla("Medicos", consulta);
        }

        public DataTable filtrarPorEspecialidad(string filtro, string idEspecialidad)
        {
            string consulta = @"
                SELECT
                    M.Legajo AS legajo,
                    M.Dni AS dni,
                    M.Nombre AS nombre,
                    M.Apellido AS apellido,
                    M.Sexo AS sexo,
                    M.Nacionalidad AS nacionalidad,
                    M.FechaNacimiento AS fechaNacimiento,
                    M.Direccion AS direccion,
                    M.Email AS email,
                    M.Telefono AS telefono,
                    ESP.Nombre AS especialidad,
                    L.Nombre AS localidad,
                    PR.Nombre AS provincia
                FROM Medicos M
                INNER JOIN Especialidades ESP
                    ON M.IdEspecialidad = ESP.IdEspecialidad
                INNER JOIN Localidades L
                    ON M.IdLocalidad = L.IdLocalidad
                INNER JOIN Provincias PR
                    ON L.IdProvincia = PR.IdProvincia
                WHERE M.Activo = 1
                AND M.IdEspecialidad = '" + idEspecialidad.Replace("'", "''") + @"'
                AND (
                    M.Nombre LIKE '%" + filtro.Replace("'", "''") + @"%'
                    OR M.Apellido LIKE '%" + filtro.Replace("'", "''") + @"%'
                    OR M.Legajo LIKE '%" + filtro.Replace("'", "''") + @"%'
                )";

            return ds.ObtenerTabla("Medicos", consulta);
        }

        public bool atiendeElDia(string legajo, string dia)
        {
            string consulta = "SELECT Legajo FROM MedicoHorarios WHERE Legajo = '" +
                legajo.Replace("'", "''") + "' AND Dia = '" + dia + "'";

            return ds.existe(consulta);
        }

        public DataTable getHorarioDelDia(string legajo, string dia)
        {
            string consulta = "SELECT HoraDesde, HoraHasta FROM MedicoHorarios WHERE Legajo = '" +
                legajo.Replace("'", "''") + "' AND Dia = '" + dia + "'";

            return ds.ObtenerTabla("MedicoHorarios", consulta);
        }

        public bool existeLegajo(string legajo)
        {
            string consulta = "SELECT Legajo FROM Medicos WHERE Legajo = '" + legajo + "'";
            return ds.existe(consulta);
        }

        public bool existeDNI(string dni)
        {
            string consulta = "SELECT Dni FROM Medicos WHERE Dni = '" + dni + "'";
            return ds.existe(consulta);
        }

        private string generarIdHorario()
        {
            string consulta = "SELECT ISNULL (MAX(CAST(SUBSTRING(IdMedicoHorario, 4, 5) AS INT)), 0) + 1 AS Siguiente FROM MedicoHorarios";
            DataTable tabla = ds.ObtenerTabla("MedicoHorarios", consulta);
            int siguiente = Convert.ToInt32(tabla.Rows[0]["Siguiente"]);
            return "HOR" + siguiente.ToString("D5");
        }

        private void ArmarParametrosHorarioAgregar(ref SqlCommand comando, string legajo, string dia, TimeSpan desde, TimeSpan hasta)
        {
            comando.Parameters.AddWithValue("@IdMedicoHorario", generarIdHorario());
            comando.Parameters.AddWithValue("@Legajo", legajo);
            comando.Parameters.AddWithValue("@Dia", dia);
            comando.Parameters.AddWithValue("@HoraDesde", desde);
            comando.Parameters.AddWithValue("@HoraHasta", hasta);
        }

        public bool agregarHorario(string legajo, string dia, TimeSpan desde, TimeSpan hasta)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosHorarioAgregar(ref comando, legajo, dia, desde, hasta);
            int filas = ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarHorario");
            return filas == 1;
        }

        public bool existeUsuario(string usuario)
        {
            string usuarioEscapado = usuario.Replace("'", "''");

            string consultaMedicos = "SELECT Usuario FROM Medicos WHERE Usuario = '" + usuarioEscapado + "'";
            string consultaAdmins = "SELECT Usuario FROM Administradores WHERE Usuario = '" + usuarioEscapado + "'";

            return ds.existe(consultaMedicos) || ds.existe(consultaAdmins);
        }

        private void ArmarParametrosMedicoAgregar(ref SqlCommand comando, Entidades.Medico m)
        {
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = m.getLegajo();
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = m.getDni();
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = m.getNombre();
            comando.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = m.getApellido();
            comando.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = m.getSexo();
            comando.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = m.getNacionalidad();
            comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = m.getFechaNacimiento();
            comando.Parameters.Add("@Direccion", SqlDbType.VarChar, 100).Value = m.getDireccion();
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = m.getEmail();
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = m.getTelefono();
            comando.Parameters.Add("@IdLocalidad", SqlDbType.Char, 8).Value = m.getIdLocalidad();
            comando.Parameters.Add("@IdEspecialidad", SqlDbType.Char, 8).Value = m.getIdEspecialidad();

            comando.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value =
                string.IsNullOrWhiteSpace(m.getUsuario()) ? (object)DBNull.Value : m.getUsuario();

            comando.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value =
                string.IsNullOrWhiteSpace(m.getClave()) ? (object)DBNull.Value : m.getClave();
        }

        public int agregarMedico(Entidades.Medico m)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicoAgregar(ref comando, m);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarMedico");
        }

        public DataTable getMedicoPorLegajo(string legajo)
        {
            string consulta = @"
                SELECT M.Legajo, M.Dni, M.Nombre, M.Apellido, M.Sexo, M.Nacionalidad, M.FechaNacimiento,
                    M.Direccion, M.Email, M.Telefono, M.IdLocalidad, L.IdProvincia, M.IdEspecialidad
                FROM Medicos M
                INNER JOIN Localidades L ON M.IdLocalidad = L.IdLocalidad
                WHERE M.Legajo = '" + legajo.Replace("'", "''") + "'";

            return ds.ObtenerTabla("Medico", consulta);
        }

        public DataTable getHorarios(string legajo)
        {
            string consulta = "SELECT Dia, HoraDesde, HoraHasta FROM MedicoHorarios WHERE Legajo = '"
                + legajo.Replace("'", "''") + "'";

            return ds.ObtenerTabla("MedicoHorarios", consulta);
        }

        private void armarParametrosModificar(ref SqlCommand comando, Medico m)
        {
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = m.getLegajo();
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = m.getDni();
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = m.getNombre();
            comando.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = m.getApellido();
            comando.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = m.getSexo();
            comando.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = m.getNacionalidad();
            comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = m.getFechaNacimiento();
            comando.Parameters.Add("@Direccion", SqlDbType.VarChar, 100).Value = m.getDireccion();
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = m.getEmail();
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = m.getTelefono();
            comando.Parameters.Add("@IdLocalidad", SqlDbType.Char, 8).Value = m.getIdLocalidad();
            comando.Parameters.Add("@IdEspecialidad", SqlDbType.Char, 8).Value = m.getIdEspecialidad();
        }

        public int modificarMedico(Medico m)
        {
            SqlCommand comando = new SqlCommand();
            armarParametrosModificar(ref comando, m);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spModificarMedico");
        }

        public int eliminarHorarios(string legajo)
        {
            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            return ds.EjecutarProcedimientoAlmacenado(comando, "spEliminarHorariosMedico");
        }

        public int bajaMedico(string legajo)
        {
            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            return ds.EjecutarProcedimientoAlmacenado(comando, "spBajaMedico");
        }

        public string getUsuarioPorLegajo(string legajo)
        {
            string consulta = "SELECT Usuario FROM Medicos WHERE Legajo = '" + legajo.Replace("'", "''") + "'";
            DataTable tabla = ds.ObtenerTabla("Medicos", consulta);

            if (tabla.Rows.Count == 0 || tabla.Rows[0]["Usuario"] == DBNull.Value)
            {
                return "";
            }
            return tabla.Rows[0]["Usuario"].ToString();
        }

        private void ArmarParametrosUsuarioModificar(ref SqlCommand comando, string legajo, string usuario, string clave)
        {
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;
            comando.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = clave;
        }

        public int modificarUsuario (string legajo, string usuario, string clave)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosUsuarioModificar(ref comando, legajo, usuario, clave);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spModificarUsuario");
        }
    }
}
