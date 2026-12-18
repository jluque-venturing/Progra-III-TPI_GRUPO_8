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
        NegocioTurno negocioTurno = new NegocioTurno();
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            if (u == null || u.Tipo != 'M')
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblUsuario.Text =  "Médico: " + u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                gvMisTurnos.DataSource = negocioTurno.getTurnosMedico(u.Legajo);
                gvMisTurnos.DataBind();
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();/*vacia la sesion*/
            Session.Abandon();/*elimina la sesion*/
            Response.Redirect("Login.aspx");
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            txtFechaDesde.Text = "";
            txtFechaHasta.Text = "";
            ddlAsistencia.SelectedIndex = 0;
            gvMisTurnos.PageIndex = 0;
            gvMisTurnos.EditIndex = -1;
            CargarTurnos();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) {
                return;
            }

            gvMisTurnos.PageIndex = 0;
            gvMisTurnos.EditIndex = -1;
            CargarTurnos();
        }

        private void CargarTurnos()
        {
            Usuario u = (Usuario)Session["usuario"];

            gvMisTurnos.DataSource = negocioTurno.filtrarTurnosDelMedico(u.Legajo, txtFechaDesde.Text, txtFechaHasta.Text, ddlAsistencia.SelectedValue, txtBuscar.Text.Trim());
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

        protected void gvMisTurnos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblMensajeAsistencia.ForeColor = System.Drawing.Color.Red;

            GridViewRow fila = gvMisTurnos.Rows[e.RowIndex];

            DropDownList ddlAsistencia = (DropDownList)fila.FindControl("ddlEditAsistencia");
            TextBox txtObservacion = (TextBox)fila.FindControl("txtEditObservacion");

            string estado = ddlAsistencia.SelectedValue;
            string observacion = txtObservacion.Text.Trim();

            if (estado == "Presente" && string.IsNullOrWhiteSpace(observacion))
            {
                lblMensajeAsistencia.Text = "Debe ingresar una observación para marcar el turno como presente.";
                return;
            }

            Turno turno = new Turno();

            turno.setIdTurno(((Label)fila.FindControl("lbl_eit_idTurno")).Text);
            turno.setAsistencia(estado);
            turno.setObservacion(observacion);

            if (negocioTurno.cargarAsistencia(turno))
            {
                gvMisTurnos.EditIndex = -1;
                lblMensajeAsistencia.ForeColor = System.Drawing.Color.Green;
                lblMensajeAsistencia.Text = "Se actualizó correctamente";
                CargarTurnos();
            }
            else
            {
                lblMensajeAsistencia.Text = "No se pudo guardar la asistencia.";
            }
        }

        protected void gvMisTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMisTurnos.PageIndex = e.NewPageIndex;
            gvMisTurnos.EditIndex = -1;
            CargarTurnos();
        }
    }//Daina es capaz de leer esto :3
}
