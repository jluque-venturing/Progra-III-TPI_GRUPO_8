using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Turnos : System.Web.UI.Page
    {
        private NegocioTurno negocioTurno = new NegocioTurno();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
        private NegocioMedico negocioMedico = new NegocioMedico();
        private NegocioPaciente negocioPaciente = new NegocioPaciente();

        // Verifica que el usuario tenga una sesión iniciada y sea administrador.
        // En la primera carga muestra los turnos y carga las especialidades.
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            if (u == null || u.Tipo != 'A')
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblUsuario.Text = "Administrador: " + u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                cargarFiltroEspecialidades();
                cargarGvTurnosFiltrados();
                cargarEspecialidades();
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            cargarGvTurnosFiltrados();
        }

        private void cargarGvTurnosFiltrados()
        {
            DataTable dt = negocioTurno.filtrarTurnosDeTodosLosMedicos(txtBuscarTurno.Text.Trim(), txtFechaDesde.Text, txtFechaHasta.Text, ddlFiltroEspecialidad.SelectedValue);

            gvTurnos.DataSource = dt;
            gvTurnos.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            ddlFiltroEspecialidad.SelectedIndex = 0;
            txtFechaDesde.Text = "";
            txtFechaHasta.Text = "";
            gvTurnos.PageIndex = 0;
            cargarGvTurnosFiltrados();
        }

        protected void btnFiltro_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            gvTurnos.PageIndex = 0;
            cargarGvTurnosFiltrados();
        }

        private void cargarFiltroEspecialidades()
        {
            ddlFiltroEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlFiltroEspecialidad.DataTextField = "Nombre";
            ddlFiltroEspecialidad.DataValueField = "IdEspecialidad";
            ddlFiltroEspecialidad.DataBind();
            ddlFiltroEspecialidad.Items.Insert(0, new ListItem("Todas", ""));
        }

        
        private void cargarEspecialidades()
        {
            ddlEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlEspecialidad.DataTextField = "Nombre";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Items.Insert(0, new ListItem("-- Seleccionar --", "0"));
        }

        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccionar --", "0"));
            LimpiarHorarios();

            if (ddlEspecialidad.SelectedValue == "0") return;//si no se eligio especialidad, no se cargan medicos

            DataTable medicos = negocioMedico.filtrarPorEspecialidad("", ddlEspecialidad.SelectedValue);

            foreach (DataRow fila in medicos.Rows)
            {
                string nombreCompleto = fila["apellido"] + ", " + fila["nombre"];//muestra el ddlmedicos con apellido, nombre
                ddlMedico.Items.Add(new ListItem(nombreCompleto, fila["legajo"].ToString()));
            }
        }

        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarHorarios();
        }

        private void LimpiarHorarios()
        {
            lblMensajeFecha.Text = "";
            ddlHorario.Items.Clear();
            ddlHorario.Items.Add(new ListItem("-- Seleccionar --", "0"));
        }

        private void CargarHorarios()
        {
            LimpiarHorarios();

            if (ddlMedico.SelectedValue == "0") return;

            foreach (string hora in negocioMedico.horariosDelMedico(ddlMedico.SelectedValue))
            {
                ddlHorario.Items.Add(new ListItem(hora, hora));  // clave, valor
            }
        }

        // Busca un paciente por su DNI y verifica que exista y esté activo.
        protected void btnBuscarPaciente_Click(object sender, EventArgs e)
        {
            lblPaciente.ForeColor = System.Drawing.Color.Red;

            if (!Page.IsValid)
                return;

            Paciente p = negocioPaciente.buscarPorDni(txtDNI.Text.Trim());

            if (p == null)
            {
                lblPaciente.Text = "No existe un paciente con ese DNI";
                return;
            }

            if (!p.getActivo())
            {
                lblPaciente.Text = "El paciente está dado de baja";
                return;
            }

            lblPaciente.ForeColor = System.Drawing.Color.Black;
            lblPaciente.Text = p.getApellido() + ", " + p.getNombre();
        }

        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || !ValidarFecha())
                return;

            lblMensaje.ForeColor = System.Drawing.Color.Red;

            Paciente p = negocioPaciente.buscarPorDni(txtDNI.Text.Trim());

            if (p == null)
            {
                lblMensaje.Text = "No existe un paciente con ese DNI";
                return;
            }

            if (!p.getActivo())
            {
                lblMensaje.Text = "El paciente está dado de baja";
                return;
            }

            DateTime fecha = DateTime.Parse(txtFecha.Text);
            bool horarioLibre = false;

            foreach (string hora in negocioMedico.horariosDisponibles(ddlMedico.SelectedValue, fecha))
            {
                if (hora == ddlHorario.SelectedValue)
                {
                    horarioLibre = true;
                }
            }

            if (!horarioLibre)
            {
                lblMensaje.Text = "El horario elegido no está disponible ese día (ocupado, ya pasó o fuera del horario del médico)";
                return;
            }

            Turno t = new Turno();
            t.setLegajo(ddlMedico.SelectedValue);
            t.setIdPaciente(p.getIdPaciente());
            t.setFecha(DateTime.Parse(txtFecha.Text));
            t.setHora(TimeSpan.Parse(ddlHorario.SelectedValue).Hours);

            if (t.getFecha().Date.AddHours(t.getHora()) <= DateTime.Now)
            {
                lblMensaje.Text = "No se puede asignar un turno en un horario que ya pasó";
                return;
            }

            NegocioTurno.ResultadoAsignacion resultado = negocioTurno.agregarTurnoSiEstaLibre(t);

            if (resultado == NegocioTurno.ResultadoAsignacion.Asignado)
            {
                LimpiarControles();
                cargarGvTurnosFiltrados();
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se asignó el turno correctamente";
            }
            else if (resultado == NegocioTurno.ResultadoAsignacion.MedicoOcupado)
            {
                lblMensaje.Text = "El médico ya tiene un turno en ese horario";
            }
            else if (resultado == NegocioTurno.ResultadoAsignacion.PacienteOcupado)
            {
                lblMensaje.Text = "El paciente ya tiene un turno en ese horario";
            }
            else
            {
                lblMensaje.Text = "No se pudo asignar el turno. El médico o el paciente ya tienen un turno en ese horario";
            }
        }

        private void LimpiarControles()
        {
            ddlEspecialidad.SelectedIndex = 0;
            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccionar --", "0"));
            txtFecha.Text = "";
            LimpiarHorarios();
            txtDNI.Text = "";
            lblPaciente.ForeColor = System.Drawing.Color.Black;
            lblPaciente.Text = "Ingrese un DNI para buscar al paciente";
        }

        private bool ValidarFecha()
        {
            lblMensajeFecha.Text = "";

            if (txtFecha.Text == "")
            {
                lblMensajeFecha.Text = "Seleccione una fecha";
                return false;
            }

            DateTime fecha = Convert.ToDateTime(txtFecha.Text);

            if (fecha.Date < DateTime.Today)
            {
                lblMensajeFecha.Text = "La fecha no puede ser anterior a hoy";
                return false;
            }

            if (ddlMedico.SelectedValue == "0")
            {
                lblMensajeFecha.Text = "Seleccione un médico";
                return false;
            }


            if (!negocioMedico.atiendeElDia(ddlMedico.SelectedValue, fecha))
            {
                lblMensajeFecha.Text = "El médico no atiende los días " + negocioMedico.nombreDelDia(fecha);
                return false;
            }

            return true;
        }

      
    }
}