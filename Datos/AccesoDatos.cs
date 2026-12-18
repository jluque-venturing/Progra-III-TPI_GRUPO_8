using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Datos
{
    class AccesoDatos
    {
        String rutaBDClinica = @"Data Source=localhost\sqlexpress;Initial Catalog=clinicaGrupo8;Integrated Security=True";  // Cadena de conexión

        public AccesoDatos()
        {
        }

        private SqlConnection ObtenerConexion() // Devuelve una conexión SQL
        {
            SqlConnection cn = new SqlConnection(rutaBDClinica);  // Instancia una conexión hacia la db por la cadena de conexión
            try
            {
                cn.Open();
                return cn;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private SqlDataAdapter ObtenerAdaptador(String consultaSql, SqlConnection cn)
        {
            SqlDataAdapter adaptador;
            try
            {
                adaptador = new SqlDataAdapter(consultaSql, cn);
                return adaptador;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public DataTable ObtenerTabla(String NombreTabla, String Sql)
        {
            DataSet ds = new DataSet();
            SqlConnection Conexion = ObtenerConexion();
            SqlDataAdapter adp = ObtenerAdaptador(Sql, Conexion);
            adp.Fill(ds, NombreTabla);
            Conexion.Close();
            return ds.Tables[NombreTabla];
        }
        public DataTable ObtenerTabla(String NombreTabla, SqlCommand Comando)
        {
            DataSet ds = new DataSet();
            SqlConnection Conexion = ObtenerConexion();
            Comando.Connection = Conexion;
            SqlDataAdapter adp = new SqlDataAdapter(Comando);
            adp.Fill(ds, NombreTabla);
            Conexion.Close();
            return ds.Tables[NombreTabla];
        }

        public int EjecutarProcedimientoAlmacenado(SqlCommand Comando, String NombreSP)
        {
            int FilasCambiadas;
            SqlConnection Conexion = ObtenerConexion();
            SqlCommand cmd = new SqlCommand();
            cmd = Comando;
            cmd.Connection = Conexion;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = NombreSP;
            FilasCambiadas = cmd.ExecuteNonQuery();
            Conexion.Close();
            return FilasCambiadas;
        }    

        public Boolean existe(SqlCommand Comando)
        {
            Boolean estado = false;
            SqlConnection Conexion = ObtenerConexion();
            Comando.Connection = Conexion;
            SqlDataReader datos = Comando.ExecuteReader();
            if (datos.Read()) { //Si da true es porque encontró una linea
                estado = true;
            }
            datos.Close();
            Conexion.Close();
            return estado;
        }
    }//daina es capaz de leer esto :3
}
