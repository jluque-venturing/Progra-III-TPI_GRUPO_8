using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Negocio;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            lblMensaje.Text = string.Empty;

            NegocioUsuario negocioUsuario = new NegocioUsuario();
            string usuario = txtUsuario.Text.Trim();
            string contrasenia = txtContrasena.Text.Trim();

            Usuario u = negocioUsuario.login(usuario, contrasenia);

            if (u == null)
            {
                if (negocioUsuario.medicoEstaDadoDeBaja(usuario, contrasenia))
                    lblMensaje.Text = "El usuario está dado de baja";
                else
                    lblMensaje.Text = "Usuario o contraseña incorrectos";

                txtContrasena.Text = string.Empty;
                return;
            }

            Session["usuario"] = u;

            if (u.Tipo == 'A')
                Response.Redirect("InicioAdmin.aspx");
            else
                Response.Redirect("MisTurnos.aspx");
        }
    }//Daina es capaz de leer esto :3
}
