using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using Datos;

namespace Negocio
{
    public class NegocioUsuario
    {
        DaoUsuario daoUsuario = new DaoUsuario();

        public Usuario login(string usuario, string contrasenia)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(contrasenia))
            {
                return null;
            }
            return daoUsuario.GetUsuario(usuario, contrasenia);
        }

        public bool medicoEstaDadoDeBaja(string usuario, string contrasenia)
        {
            return daoUsuario.GetEstadoMedico(usuario, contrasenia) == 2;/*el 2 significa que el medico está
                                                                          inactivo*/
        }//Daina es capaz de leer esto :3
    }
}
