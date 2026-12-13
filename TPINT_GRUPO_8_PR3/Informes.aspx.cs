using Entidades;
using Negocio;
using System;
using System.Data;
using System.Web.UI;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Informes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            if (u == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (u.Tipo != 'A')
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblUsuario.Text = u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                gvPresentes.DataSource = new DataTable();
                gvPresentes.DataBind();

                gvAusentes.DataSource = new DataTable();
                gvAusentes.DataBind();
            }
        }

        protected void btnGenerarInformes_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            if (txtFechaDesde.Text == "" || txtFechaHasta.Text == "")
            {
                lblMensaje.Text = "Seleccione ambas fechas para solicitar los informes.";
                return;
            }

            DateTime fechaDesde;
            DateTime fechaHasta;

            if (!DateTime.TryParse(txtFechaDesde.Text, out fechaDesde) ||
                !DateTime.TryParse(txtFechaHasta.Text, out fechaHasta))
            {
                lblMensaje.Text = "Ingrese fechas válidas.";
                return;
            }

            if (fechaDesde > fechaHasta)
            {
                lblMensaje.Text = "La fecha desde no puede ser posterior a la fecha hasta.";
                return;
            }

            lblMensaje.Text = "";
            MostrarPorcentajes(fechaDesde, fechaHasta);
        }

        private void MostrarPorcentajes(DateTime desde, DateTime hasta)
        {
            NegocioInforme negocioInforme = new NegocioInforme();
            DataRow fila = negocioInforme.getAsistencia(desde, hasta).Rows[0];

            lblTotal.Text = fila["TotalAtendidos"].ToString();

            if (fila["PorcentajePresentes"] == DBNull.Value)
            {
                lblPorcentajePresentes.Text = "-- %";
                lblPorcentajeAusentes.Text = "-- %";
                return;
            }

            lblPorcentajePresentes.Text = Convert.ToDecimal(fila["PorcentajePresentes"]).ToString("0.00") + " % (" + fila["Presentes"] + ")";
            lblPorcentajeAusentes.Text = Convert.ToDecimal(fila["PorcentajeAusentes"]).ToString("0.00") + " % (" + fila["Ausentes"] + ")";
        }
    }
}
