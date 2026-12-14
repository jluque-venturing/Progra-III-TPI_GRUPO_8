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
            gvMisTurnos.PageIndex = 0;
            CargarTurnos();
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

            gvMisTurnos.DataSource = negocioTurno.filtrarTurnosDelMedico(u.Legajo, LeerFecha(txtFechaDesde), LeerFecha(txtFechaHasta), ddlAsistencia.SelectedValue, txtBuscar.Text.Trim());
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

        /*
            Este metodo: 
            Obtiene la fila que se está editando.
            Recupera el DropDownList y el TextBox mediante FindControl.
            Comprueba que, si la asistencia es Presente, exista una observación.
            Obtiene el identificador del turno mediante DataKeys.
            Crea un objeto Turno y le asigna los valores.
            Llama a cargarAsistencia() para guardar los datos.
            Si se guarda correctamente, establece EditIndex = -1 y recarga el listado.
         */
        protected void gvMisTurnos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            e.Cancel = true;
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

            turno.setIdTurno(gvMisTurnos.DataKeys[e.RowIndex].Value.ToString());
            turno.setAsistencia(estado);
            turno.setObservacion(observacion);

            NegocioTurno negocioTurno = new NegocioTurno();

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
            gvMisTurnos.PageIndex = e.NewPageIndex;
            CargarTurnos();
        }
    }
}
