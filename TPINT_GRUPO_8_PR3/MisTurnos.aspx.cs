using System;
using Entidades;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Negocio;

namespace TPINT_GRUPO_8_PR3
{
    public partial class MisTurnos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            if (u == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (u.Tipo != 'M')
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblUsuario.Text = u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                NegocioTurno negocioTurno = new NegocioTurno();

                gvMisTurnos.DataSource = negocioTurno.getTurnosMedico(u.Legajo);
                gvMisTurnos.DataBind();
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["usuario"] = null;
            Response.Redirect("Login.aspx");
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {

        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            gvMisTurnos.PageIndex = 0;
            CargarTurnos();
        }

        private void CargarTurnos()
        {
            Usuario u = (Usuario)Session["usuario"];
            NegocioTurno negocioTurno = new NegocioTurno();

            gvMisTurnos.DataSource = negocioTurno.filtrarPorFechas(u.Legajo, LeerFecha(txtFechaDesde), LeerFecha(txtFechaHasta), ddlAsistencia.SelectedValue);
            gvMisTurnos.DataBind();
        }

        protected void gvMisTurnos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvMisTurnos.EditIndex = e.NewEditIndex;
            CargarTurnos();
        }

        protected void gvMisTurnos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvMisTurnos.EditIndex = -1;
            CargarTurnos();
        }

        private DateTime? LeerFecha(TextBox txt)
        {
            DateTime fecha;
            if (DateTime.TryParse(txt.Text, out fecha))
            {
                return fecha;
            }
            return null;
        }

        protected void gvMisTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            gvMisTurnos.PageIndex = e.NewPageIndex;

            NegocioTurno negocioTurno = new NegocioTurno();

            gvMisTurnos.DataSource = negocioTurno.getTurnosMedico(u.Legajo);
            gvMisTurnos.DataBind();
        }
    }
}
