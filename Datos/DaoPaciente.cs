using Entidades;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoPaciente
    {
        private AccesoDatos ds = new AccesoDatos();

        public DataTable getTablaPacientes()
        {
            string consulta = @"
                SELECT
                    P.IdPaciente AS idPaciente,
                    P.Dni AS dni,
                    P.Nombre AS nombre,
                    P.Apellido AS apellido,
                    P.Sexo AS sexo,
                    P.Nacionalidad AS nacionalidad,
                    P.FechaNacimiento AS fechaNacimiento,
                    P.Direccion AS direccion,
                    P.Email AS email,
                    P.Telefono AS telefono,
                    L.Nombre AS localidad,
                    PR.Nombre AS provincia
                FROM Pacientes P
                INNER JOIN Localidades L
                    ON P.IdLocalidad = L.IdLocalidad
                INNER JOIN Provincias PR
                    ON L.IdProvincia = PR.IdProvincia
                WHERE P.Activo = 1";

            return ds.ObtenerTabla("Pacientes", consulta);
        }

        public DataTable buscarPacientes(string filtro)
        {
            string consulta = @"
                SELECT
                    P.IdPaciente AS idPaciente,
                    P.Dni AS dni,
                    P.Nombre AS nombre,
                    P.Apellido AS apellido,
                    P.Sexo AS sexo,
                    P.Nacionalidad AS nacionalidad,
                    P.FechaNacimiento AS fechaNacimiento,
                    P.Direccion AS direccion,
                    P.Email AS email,
                    P.Telefono AS telefono,
                    L.Nombre AS localidad,
                    PR.Nombre AS provincia
                FROM Pacientes P
                INNER JOIN Localidades L
                    ON P.IdLocalidad = L.IdLocalidad
                INNER JOIN Provincias PR
                    ON L.IdProvincia = PR.IdProvincia
                WHERE P.Activo = 1
                  AND (P.Nombre LIKE @Filtro
                    OR P.Apellido LIKE @Filtro
                    OR P.Dni LIKE @Filtro)";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@Filtro", SqlDbType.VarChar, 200).Value = "%" + filtro + "%";

            return ds.ObtenerTabla("Pacientes", comando);
        }

        public bool existePaciente(string dni)
        {
            SqlCommand comando = new SqlCommand("SELECT Dni FROM Pacientes WHERE Dni = @Dni");
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = dni;

            return ds.existe(comando);
        }

        public DataTable getPacientePorDni(string dni)
        {
            SqlCommand comando = new SqlCommand("SELECT IdPaciente, Nombre, Apellido, Activo FROM Pacientes WHERE Dni = @Dni");
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = dni;

            return ds.ObtenerTabla("Paciente", comando);
        }

        public string generarIdPaciente()
        {
            string consulta = "SELECT MAX(IdPaciente) AS Ultimo FROM Pacientes";
            object ultimo = ds.ObtenerTabla("Pacientes", consulta).Rows[0]["Ultimo"];

            if (ultimo == DBNull.Value)
            {
                return "PAC00001";
            }

            int numeroUltimo = int.Parse(ultimo.ToString().Substring(3));
            int numeroSiguiente = numeroUltimo + 1;
            return "PAC" + numeroSiguiente.ToString("D5");
        }

        public int agregarPaciente(Paciente p)
        {
            SqlCommand comando = new SqlCommand();
            armarParametrosAgregar(comando, p);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spAgregarPaciente");
        }

        public int modificarPaciente(Paciente p)
        {
            SqlCommand comando =new SqlCommand();
            armarParametrosModificar(comando, p);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spModificarPaciente");
        }

        public int reactivarPaciente(Paciente p)
        {
            SqlCommand comando = new SqlCommand();
            armarParametrosModificar(comando, p);
            return ds.EjecutarProcedimientoAlmacenado(comando, "spReactivarPaciente");
        }

        public int bajaPaciente(string dni)
        {
            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = dni;
            return ds.EjecutarProcedimientoAlmacenado(comando, "spBajaPaciente");
        }

        private void armarParametrosAgregar(SqlCommand comando, Paciente p)
        {
            comando.Parameters.Add("@IdPaciente", SqlDbType.Char, 8).Value = p.getIdPaciente();
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = p.getDni();
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = p.getNombre();
            comando.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = p.getApellido();
            comando.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = p.getSexo();
            comando.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = p.getNacionalidad();
            comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = p.getFechaNacimiento();
            comando.Parameters.Add("@Direccion", SqlDbType.VarChar, 100).Value = p.getDireccion();
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = p.getEmail();
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = p.getTelefono();
            comando.Parameters.Add("@IdLocalidad", SqlDbType.Char, 8).Value = p.getIdLocalidad();
        }

        private void armarParametrosModificar (SqlCommand comando, Paciente p)
        {
            comando.Parameters.Add("@Dni", SqlDbType.Char, 15).Value = p.getDni();
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = p.getNombre();
            comando.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = p.getApellido();
            comando.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = p.getSexo();
            comando.Parameters.Add("@Nacionalidad", SqlDbType.VarChar, 50).Value = p.getNacionalidad();
            comando.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = p.getFechaNacimiento();
            comando.Parameters.Add("@Direccion", SqlDbType.VarChar, 100).Value = p.getDireccion();
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = p.getEmail();
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = p.getTelefono();
            comando.Parameters.Add("@IdLocalidad", SqlDbType.Char, 8).Value = p.getIdLocalidad();
        }

        public DataTable getTablaProvincias()
        {
            string consulta = @"
        SELECT IdProvincia, Nombre
        FROM Provincias
        ORDER BY Nombre";

            return ds.ObtenerTabla("Provincias", consulta);
        }

        public DataTable getTablaLocalidades(string idProvincia)
        {
            string consulta = @"
        SELECT IdLocalidad, Nombre
        FROM Localidades
        WHERE IdProvincia = @IdProvincia
        ORDER BY Nombre";

            SqlCommand comando = new SqlCommand(consulta);
            comando.Parameters.Add("@IdProvincia", SqlDbType.Char, 8).Value = idProvincia;

            return ds.ObtenerTabla("Localidades", comando);
        }

        public DataTable filtrarPacientes(string filtro, string idProvincia, string sexo)
        {
            string consulta = @"
        SELECT
            P.IdPaciente AS idPaciente,
            P.Dni AS dni,
            P.Nombre AS nombre,
            P.Apellido AS apellido,
            P.Sexo AS sexo,
            P.Nacionalidad AS nacionalidad,
            P.FechaNacimiento AS fechaNacimiento,
            P.Direccion AS direccion,
            P.Email AS email,
            P.Telefono AS telefono,
            L.Nombre AS localidad,
            PR.Nombre AS provincia
        FROM Pacientes P
        INNER JOIN Localidades L
            ON P.IdLocalidad = L.IdLocalidad
        INNER JOIN Provincias PR
            ON L.IdProvincia = PR.IdProvincia
        WHERE P.Activo = 1
          AND (P.Nombre LIKE @Filtro
            OR P.Apellido LIKE @Filtro
            OR P.Dni LIKE @Filtro
            OR (P.Nombre + ' ' + P.Apellido) LIKE @Filtro
            OR (P.Apellido + ' ' + P.Nombre) LIKE @Filtro)";

            SqlCommand comando = new SqlCommand();
            comando.Parameters.Add("@Filtro", SqlDbType.VarChar, 200).Value = "%" + filtro + "%";

            if (idProvincia != "")
            {
                consulta += " AND PR.IdProvincia = @IdProvincia";
                comando.Parameters.Add("@IdProvincia", SqlDbType.Char, 8).Value = idProvincia;
            }

            if (sexo != "")
            {
                consulta += " AND P.Sexo = @Sexo";
                comando.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = sexo;
            }

            comando.CommandText = consulta;

            return ds.ObtenerTabla("Pacientes", comando);
        }
    }//Daina es capaz de leer esto :3
}