using Entidades;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DaoUsuario
    {
        private AccesoDatos ds = new AccesoDatos();

        private void ArmarParametrosLogin(SqlCommand comando, string usuario, string clave)
        {
            comando.Parameters.Add("@Usuario", SqlDbType.VarChar, 30).Value = usuario;
            comando.Parameters.Add("@Clave", SqlDbType.VarChar, 30).Value = clave;
        }

        public Usuario GetUsuario(string usuario, string clave)
        {
            SqlCommand comandoAdmin = new SqlCommand("SELECT Nombre, Apellido FROM Administradores WHERE Usuario = @Usuario AND Clave = @Clave");
            ArmarParametrosLogin(comandoAdmin, usuario, clave);
            DataTable tablaAdmin = ds.ObtenerTabla("Administradores", comandoAdmin);

            if (tablaAdmin.Rows.Count > 0)
            {
                Usuario admin = new Usuario();
                admin.usuario = usuario;
                admin.Clave = clave;
                admin.Tipo = 'A'; 
                admin.Nombre = tablaAdmin.Rows[0]["Nombre"].ToString();
                admin.Apellido = tablaAdmin.Rows[0]["Apellido"].ToString();
                admin.Legajo = null;
                return admin;
            }

            SqlCommand comandoMedico = new SqlCommand("SELECT Nombre, Apellido, Legajo FROM Medicos WHERE Usuario = @Usuario AND Clave = @Clave AND Activo = 1");
            ArmarParametrosLogin(comandoMedico, usuario, clave);
            DataTable tablaMedico = ds.ObtenerTabla("Medicos", comandoMedico);

            if (tablaMedico.Rows.Count > 0)
            {
                Usuario medico = new Usuario();
                medico.usuario = usuario;
                medico.Clave = clave;
                medico.Tipo = 'M';
                medico.Nombre = tablaMedico.Rows[0]["Nombre"].ToString();
                medico.Apellido = tablaMedico.Rows[0]["Apellido"].ToString();
                medico.Legajo = tablaMedico.Rows[0]["Legajo"].ToString();
                return medico;
            }

            return null;
        }

        public int GetEstadoMedico(string usuario, string clave)
        {
            SqlCommand comando = new SqlCommand("SELECT Activo FROM Medicos WHERE Usuario = @Usuario AND Clave = @Clave");
            ArmarParametrosLogin(comando, usuario, clave);
            DataTable tabla = ds.ObtenerTabla("Medicos", comando);

            if (tabla.Rows.Count == 0)
            {
                return 0;
            }

            bool activo = Convert.ToBoolean(tabla.Rows[0]["Activo"]);

            if (activo)
            {
                return 1;
            }
            return 2;/*existe el medico pero esta inactivo*/
        }
    }//Daina es capaz de leer esto :3
}
