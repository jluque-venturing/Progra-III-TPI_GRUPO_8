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
        // Verifica que el usuario tenga una sesión iniciada y sea administrador.
        // En la primera carga muestra los turnos y carga las especialidades.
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
                cargarFiltroEspecialidades();
                cargarGvTurnos();
                cargarEspecialidades();
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["usuario"] = null;
            Response.Redirect("Login.aspx");
        }

        // Controla el cambio de página del GridView y vuelve a cargar los resultados.
        protected void gvTurnos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTurnos.PageIndex = e.NewPageIndex;
            cargarGvTurnos();
        }

        // Ejecuta la búsqueda de turnos utilizando el texto ingresado.
        // Si el campo está vacío, muestra todos los turnos activos.
        private void cargarGvTurnos()
        {
            NegocioTurno negocioTurno = new NegocioTurno();

            DataTable dt = negocioTurno.filtrarTurnosDeTodosLosMedicos(txtBuscarTurno.Text.Trim(), LeerFecha(txtFechaDesde), LeerFecha(txtFechaHasta), ddlFiltroEspecialidad.SelectedValue);

            gvTurnos.DataSource = dt;
            gvTurnos.DataBind();
        }

        // Ejecuta la búsqueda cuando el usuario presiona el botón Buscar.
        // Vuelve a la primera página para evitar mostrar una página inexistente.
        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvTurnos.PageIndex = 0;
            cargarGvTurnos();
        }

        protected void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            gvTurnos.PageIndex = 0;
            cargarGvTurnos();
        }

        private void cargarFiltroEspecialidades()
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            ddlFiltroEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlFiltroEspecialidad.DataTextField = "Nombre";
            ddlFiltroEspecialidad.DataValueField = "IdEspecialidad";
            ddlFiltroEspecialidad.DataBind();
        }

        private DateTime? LeerFecha(TextBox txt)
        {
            DateTime fecha;
            if (DateTime.TryParse(txt.Text, out fecha))
                return fecha;
            return null;
        }

        // Obtiene las especialidades disponibles y las carga en el DropDownList.
        private void cargarEspecialidades()
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();

            ddlEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlEspecialidad.DataTextField = "Nombre";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
        }

        // Actualiza la lista de médicos según la especialidad seleccionada.
        protected void ddlEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccionar --", "0"));
            LimpiarHorarios();

            if (ddlEspecialidad.SelectedValue == "0") return;

            NegocioMedico negocioMedico = new NegocioMedico();
            DataTable medicos = negocioMedico.filtrarPorEspecialidad("", ddlEspecialidad.SelectedValue);

            foreach (DataRow fila in medicos.Rows)
            {
                string nombreCompleto = fila["apellido"] + ", " + fila["nombre"];
                ddlMedico.Items.Add(new ListItem(nombreCompleto, fila["legajo"].ToString()));
            }
        }

        // Los horarios dependen del médico: si cambia, se vuelven a cargar.
        protected void ddlMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            LimpiarHorarios();

            if (txtFecha.Text != "")
                CargarHorarios();
        }

        protected void txtFecha_TextChanged(object sender, EventArgs e)
        {
            CargarHorarios();
        }

        private void LimpiarHorarios()
        {
            lblMensajeFecha.Text = "";
            ddlHorario.Items.Clear();
            ddlHorario.Items.Add(new ListItem("-- Seleccionar --", "0"));
        }

        // Limpia los horarios y carga los disponibles para el médico y la fecha seleccionados.
        private void CargarHorarios()
        {
            LimpiarHorarios();

            if (!ValidarFecha()) return;

            NegocioMedico negocioMedico = new NegocioMedico();

            foreach (string hora in negocioMedico.horariosDisponibles(ddlMedico.SelectedValue, DateTime.Parse(txtFecha.Text)))
                ddlHorario.Items.Add(new ListItem(hora, hora));
        }

        // Busca un paciente por su DNI y verifica que exista y esté activo.
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            ViewState["IdPaciente"] = null;
            lblPaciente.ForeColor = System.Drawing.Color.Red;

            if (!Page.IsValid)
                return;

            NegocioPaciente negocioPaciente = new NegocioPaciente();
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

            ViewState["IdPaciente"] = p.getIdPaciente();
            lblPaciente.ForeColor = System.Drawing.Color.Black;
            lblPaciente.Text = p.getApellido() + ", " + p.getNombre();
        }

        // Valida los datos ingresados y solicita la asignación del turno.
        protected void btnAsignar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || !ValidarFecha())
                return;

            if (ViewState["IdPaciente"] == null)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Busque un paciente antes de asignar el turno";
                return;
            }

            Turno t = new Turno();
            t.setLegajo(ddlMedico.SelectedValue);
            t.setIdPaciente(ViewState["IdPaciente"].ToString());
            t.setFecha(DateTime.Parse(txtFecha.Text));
            t.setHora(TimeSpan.Parse(ddlHorario.SelectedValue).Hours);

            NegocioTurno negocioTurno = new NegocioTurno();

            if (negocioTurno.agregarTurnoSiEstaLibre(t))
            {
                LimpiarControles();
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se asignó el turno correctamente";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "El médico ya tiene un turno en ese horario";
            }
        }

        // Restablece los controles del formulario después de asignar un turno.
        private void LimpiarControles()
        {
            ddlEspecialidad.SelectedIndex = 0;
            ddlMedico.Items.Clear();
            ddlMedico.Items.Add(new ListItem("-- Seleccionar --", "0"));
            txtFecha.Text = "";
            LimpiarHorarios();
            txtDNI.Text = "";
            ViewState["IdPaciente"] = null;
            lblPaciente.ForeColor = System.Drawing.Color.Black;
            lblPaciente.Text = "Ingrese un DNI para buscar al paciente";
        }

        // Comprueba que la fecha sea válida, no sea anterior al día actual
        // y que el médico seleccionado atienda ese día.
        private bool ValidarFecha()
        {
            lblMensajeFecha.Text = "";

            DateTime fecha;

            if (!DateTime.TryParse(txtFecha.Text, out fecha))
            {
                lblMensajeFecha.Text = "Seleccione una fecha";
                return false;
            }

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

            NegocioMedico negocioMedico = new NegocioMedico();

            if (!negocioMedico.atiendeElDia(ddlMedico.SelectedValue, fecha))
            {
                lblMensajeFecha.Text = "El médico no atiende los días " + negocioMedico.nombreDelDia(fecha);
                return false;
            }

            return true;
        }
    }
}