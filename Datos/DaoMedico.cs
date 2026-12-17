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
            M.Nombre LIKE @Filtro
            OR M.Apellido LIKE @Filtro
            OR M.Legajo LIKE @Filtro
            OR M.Dni LIKE @Filtro
            OR (M.Nombre + ' ' + M.Apellido) LIKE @Filtro
            OR (M.Apellido + ' ' + M.Nombre) LIKE @Filtro
        )";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Filtro", SqlDbType.VarChar, 200).Value = "%" + filtro + "%";

            return ds.ObtenerTabla("Medicos", comando);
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
                AND M.IdEspecialidad = @IdEspecialidad
                AND (
                    M.Nombre LIKE @Filtro
                    OR M.Apellido LIKE @Filtro
                    OR M.Legajo LIKE @Filtro
                    OR M.Dni LIKE @Filtro
                    OR (M.Nombre + ' ' + M.Apellido) LIKE @Filtro
                    OR (M.Apellido + ' ' + M.Nombre) LIKE @Filtro
                )";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@IdEspecialidad", SqlDbType.Char, 8).Value = idEspecialidad;
            comando.Parameters.Add("@Filtro", SqlDbType.VarChar, 200).Value = "%" + filtro + "%";

            return ds.ObtenerTabla("Medicos", comando);
        }

        public bool atiendeElDia(string legajo, string dia)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT Legajo
                FROM MedicoHorarios
                WHERE Legajo = @Legajo
                AND Dia = @Dia");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Dia", SqlDbType.VarChar, 10).Value = dia;

            return ds.existe(comando);
        }

        public DataTable getHorarioMedicoDelDia(string legajo, string dia)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT HoraDesde, HoraHasta
                FROM MedicoHorarios
                WHERE Legajo = @Legajo
                AND Dia = @Dia");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Dia", SqlDbType.VarChar, 10).Value = dia;

            return ds.ObtenerTabla("MedicoHorarios", comando);
        }

        public bool existeLegajo(string legajo)
        {
            SqlCommand comando = new SqlCommand("SELECT Legajo FROM Medicos WHERE Legajo = @Legajo");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            return ds.existe(comando);
        }

        public bool existeDNI(string dni)
        {
            SqlCommand comando = new SqlCommand("SELECT Dni FROM Medicos WHERE Dni = @Dni");
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = dni;
            return ds.existe(comando);
        }

        // Devuelve los médicos (activos o no) que usan ese legajo o ese DNI.
        public DataTable getMedicosPorLegajoODni(string legajo, string dni)
        {
            SqlCommand comando = new SqlCommand("SELECT Legajo, Dni, Activo FROM Medicos WHERE Legajo = @Legajo OR Dni = @Dni");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = dni;
            return ds.ObtenerTabla("Medicos", comando);
        }

        public int reactivarMedico(Medico m)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicoAgregar(comando, m);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spReactivarMedico");
        }

        private string generarIdHorario()
        {
            string consulta = "SELECT MAX(IdMedicoHorario) AS Ultimo FROM MedicoHorarios";
            object ultimo = ds.ObtenerTabla("MedicoHorarios", consulta).Rows[0]["Ultimo"];

            if (ultimo == DBNull.Value)/*revisa si la tabla estaba vacía*/
            {
                return "HOR00001";/*entonces este es el primer horario*/
            }

            int numeroUltimo = int.Parse(ultimo.ToString().Substring(3));/*le quita el prefijo "hor"*/
            int numeroSiguiente = numeroUltimo + 1;
            return "HOR" + numeroSiguiente.ToString("D5");/*D5 significa que se formatea con 5 digitos, si el
                                                           numero siguiente no rellena esos 5 campos los campos 
                                                           de la izquierda se rellenan con ceros*/
        }

        private void ArmarParametrosHorarioAgregar(SqlCommand comando, string legajo, string dia, TimeSpan desde, TimeSpan hasta)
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
            ArmarParametrosHorarioAgregar(comando, legajo, dia, desde, hasta);
            int filas = ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarHorario");
            return filas == 1;
        }

        public bool existeUsuario(string usuario)
        {
            SqlCommand comandoMedicos = new SqlCommand("SELECT Usuario FROM Medicos WHERE Usuario = @Usuario");
            comandoMedicos.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;

            SqlCommand comandoAdmins = new SqlCommand("SELECT Usuario FROM Administradores WHERE Usuario = @Usuario");
            comandoAdmins.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;

            return ds.existe(comandoMedicos) || ds.existe(comandoAdmins);
        }

        private void ArmarParametrosMedicoAgregar(SqlCommand comando, Entidades.Medico m)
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
                string.IsNullOrWhiteSpace(m.getClave()) ? (object)DBNull.Value : m.getClave();/*si la contraseña esta vacía o es null, guarda null, sino, la contraseña en si*/
        }

        public int agregarMedico(Medico m)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosMedicoAgregar(comando, m);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarMedico");
        }

        public DataTable getMedicoPorLegajo(string legajo)
        {
            string consulta = @"
                SELECT M.Legajo, M.Dni, M.Nombre, M.Apellido, M.Sexo, M.Nacionalidad, M.FechaNacimiento,
                    M.Direccion, M.Email, M.Telefono, M.IdLocalidad, L.IdProvincia, M.IdEspecialidad
                FROM Medicos M INNER JOIN Localidades L 
                ON M.IdLocalidad = L.IdLocalidad
                WHERE M.Legajo = @Legajo";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;

            return ds.ObtenerTabla("Medico", comando);
        }

        public DataTable getHorarios(string legajo)
        {
            SqlCommand comando = new SqlCommand(@"
                SELECT Dia, HoraDesde, HoraHasta
                FROM MedicoHorarios
                WHERE Legajo = @Legajo");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;

            return ds.ObtenerTabla("MedicoHorarios", comando);
        }

        private void armarParametrosModificar(SqlCommand comando, Medico m)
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
            armarParametrosModificar(comando, m);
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
            SqlCommand comando = new SqlCommand("SELECT Usuario FROM Medicos WHERE Legajo = @Legajo");
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            DataTable tabla = ds.ObtenerTabla("Medicos", comando);

            if (tabla.Rows.Count == 0 || tabla.Rows[0]["Usuario"] == DBNull.Value)
            {
                return "";
            }
            return tabla.Rows[0]["Usuario"].ToString();
        }

        private void ArmarParametrosUsuarioModificar(SqlCommand comando, string legajo, string usuario, string clave)
        {
            comando.Parameters.Add("@Legajo", SqlDbType.Char, 8).Value = legajo;
            comando.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;
            comando.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = clave;
        }

        public int modificarUsuario (string legajo, string usuario, string clave)
        {
            SqlCommand comando = new SqlCommand();
            ArmarParametrosUsuarioModificar(comando, legajo, usuario, clave);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spModificarUsuario");
        }
    }
} //Daina es capaz de leer esto :3
