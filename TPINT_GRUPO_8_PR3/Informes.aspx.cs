using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Informes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];// Usuario logueado (proviene de Login).
                                                    // Solo se usa para validar que sea admin

            if (u == null || u.Tipo != 'A')
            {
                Response.Redirect("Login.aspx");
                return;
            }
        
            lblUsuario.Text = "Administrador: " + u.Nombre + " " + u.Apellido;

            if (!IsPostBack) {
                gvPresentes.DataSource = new DataTable();
                gvPresentes.DataBind();

                gvAusentes.DataSource = new DataTable();
                gvAusentes.DataBind();

                // Inicializa la grilla vacía para que no muestre datos hasta que el usuario genere el informe.
                gvTurnosPorEspecialidad.DataSource = new DataTable();
                gvTurnosPorEspecialidad.DataBind();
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

            // Se guardan las fechas para volver a consultar al paginar y se reinicia la paginación.
            ViewState["FechaDesde"] = fechaDesde;
            ViewState["FechaHasta"] = fechaHasta;
            gvPresentes.PageIndex = 0;
            gvAusentes.PageIndex = 0;
            gvTurnosPorEspecialidad.PageIndex = 0;

            MostrarPorcentajes(fechaDesde, fechaHasta);
            MostrarPacientes(fechaDesde, fechaHasta);
            // Llama al método que obtiene y muestra en la grilla los turnos agrupados por especialidad dentro del rango de fechas seleccionado.
            MostrarTurnosPorEspecialidad(fechaDesde, fechaHasta);
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["usuario"] = null;
            Response.Redirect("Login.aspx");
        }

        protected void gvPresentes_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            if (ViewState["FechaDesde"] == null) return;
            gvPresentes.PageIndex = e.NewPageIndex;
            NegocioInforme negocioInforme = new NegocioInforme();
            gvPresentes.DataSource = negocioInforme.getPacientesPorEstado((DateTime)ViewState["FechaDesde"], (DateTime)ViewState["FechaHasta"], "Presente");
            gvPresentes.DataBind();
        }

        protected void gvAusentes_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            if (ViewState["FechaDesde"] == null) return;
            gvAusentes.PageIndex = e.NewPageIndex;
            NegocioInforme negocioInforme = new NegocioInforme();
            gvAusentes.DataSource = negocioInforme.getPacientesPorEstado((DateTime)ViewState["FechaDesde"], (DateTime)ViewState["FechaHasta"], "Ausente");
            gvAusentes.DataBind();
        }

        protected void gvTurnosPorEspecialidad_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            if (ViewState["FechaDesde"] == null) return;
            gvTurnosPorEspecialidad.PageIndex = e.NewPageIndex;
            NegocioInforme negocioInforme = new NegocioInforme();
            gvTurnosPorEspecialidad.DataSource = negocioInforme.getTurnosPorEspecialidad((DateTime)ViewState["FechaDesde"], (DateTime)ViewState["FechaHasta"]);
            gvTurnosPorEspecialidad.DataBind();
        }

        private void MostrarPorcentajes(DateTime desde, DateTime hasta)
        {
            NegocioInforme negocioInforme = new NegocioInforme();
            DataTable asistencia = negocioInforme.getAsistencia(desde, hasta);

            int presentes = 0;
            int ausentes = 0;

            foreach (DataRow fila in asistencia.Rows)
            {
                int cantidad = Convert.ToInt32(fila["Cantidad"]);

                if (fila["Estado"].ToString() == "Presente")
                {
                    presentes = cantidad;
                }
                else if (fila["Estado"].ToString() == "Ausente")
                {
                    ausentes = cantidad;
                }
            }

            int total = presentes + ausentes;
            lblTotal.Text = total.ToString();

            if (total == 0)
            {
                lblMensaje.Text = "No hay turnos atendidos en ese período";
                lblPorcentajePresentes.Text = "-- %";
                lblPorcentajeAusentes.Text = "-- %";
                return;
            }

            decimal porcentajePresentes = presentes * 100m / total;
            decimal porcentajeAusentes = ausentes * 100m / total;

            lblPorcentajePresentes.Text = porcentajePresentes.ToString("0.00") + " % (" + presentes + ")";
            lblPorcentajeAusentes.Text = porcentajeAusentes.ToString("0.00") + " % (" + ausentes + ")";
        }

        private void MostrarPacientes(DateTime desde, DateTime hasta)
        {
            NegocioInforme negocioInforme = new NegocioInforme();

            gvPresentes.DataSource = negocioInforme.getPacientesPorEstado(desde, hasta, "Presente");
            gvPresentes.DataBind();

            gvAusentes.DataSource = negocioInforme.getPacientesPorEstado(desde, hasta, "Ausente");
            gvAusentes.DataBind();
        }

        /*
            Este codigo:
            Se encarga de mostrar los turnos por especialidad en el GridView gvTurnosPorEspecialidad
            e identificar la especialidad con mayor cantidad de turnos.
        */
        private void MostrarTurnosPorEspecialidad(DateTime desde, DateTime hasta)
        {
            NegocioInforme negocioInforme = new NegocioInforme();

            DataTable turnosPorEspecialidad = negocioInforme.getTurnosPorEspecialidad(desde, hasta);

            gvTurnosPorEspecialidad.DataSource = turnosPorEspecialidad;
            gvTurnosPorEspecialidad.DataBind();

            if (turnosPorEspecialidad.Rows.Count == 0)
            {
                lblMensaje.Text = "No hay turnos en ese período";
                lblEspecialidadMasTurnos.Text = "";
                return;
            }

            int cantidadMaxima = 0;
            List<string> especialidades = new List<string>();

            foreach (DataRow fila in turnosPorEspecialidad.Rows)
            {
                int cantidad = Convert.ToInt32(fila["Cantidad"]);
                string especialidad = fila["Especialidad"].ToString();

                if (cantidad > cantidadMaxima)
                {
                    cantidadMaxima = cantidad;
                    especialidades.Clear();
                    especialidades.Add(especialidad);
                }
                else if (cantidad == cantidadMaxima)
                {
                    especialidades.Add(especialidad);
                }
            }

            lblEspecialidadMasTurnos.Text =
                "Especialidad con más turnos: " +
                string.Join(", ", especialidades.ToArray()) +
                " (" + cantidadMaxima + " turnos)";
        }
    }
}