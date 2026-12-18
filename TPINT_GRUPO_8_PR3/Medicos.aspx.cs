using System.Web;
using Entidades;
using Negocio;
using System;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Data;
using System.Timers;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Medicos : System.Web.UI.Page
    {
        private NegocioMedico negocio = new NegocioMedico();
        private NegocioPaciente negocioPaciente = new NegocioPaciente();
        private NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();

        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario u = (Usuario)Session["usuario"];

            if (u == null || u.Tipo != 'A')
            {
                Response.Redirect("Login.aspx");
                return;
            }

            lblUsuarioLogueado.Text = "Administrador: " + u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarProvincias();
                MostrarMedicosFiltrados("");
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        private void CargarEspecialidades()
        {
            ddlEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlEspecialidad.DataTextField = "Nombre";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
            ddlEspecialidad.Items.Insert(0, new ListItem("Seleccione una especialidad...", ""));

            ddlFiltrarEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlFiltrarEspecialidad.DataTextField = "Nombre";/*texto visible columna nombre*/
            ddlFiltrarEspecialidad.DataValueField = "IdEspecialidad";
            ddlFiltrarEspecialidad.DataBind();
            ddlFiltrarEspecialidad.Items.Insert(0, new ListItem("Todas las especialidades", ""));

        }

        private void CargarProvincias()
        {
            ddlProvincia.DataSource = negocioPaciente.getTablaProvincias();
            ddlProvincia.DataTextField = "Nombre";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();
            ddlProvincia.Items.Insert(0, new ListItem("Seleccione una provincia...", ""));

        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();//si cambio la provincia, limpio las localidades

            if (!string.IsNullOrEmpty(ddlProvincia.SelectedValue))
            {
                ddlLocalidad.DataSource = negocioPaciente.getTablaLocalidades(ddlProvincia.SelectedValue);
                ddlLocalidad.DataTextField = "Nombre";
                ddlLocalidad.DataValueField = "IdLocalidad";
                ddlLocalidad.DataBind();
                ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad...", ""));
            }
        }

        // Muestra en la grilla los médicos según la especialidad elegida y el texto del buscador.
        private void MostrarMedicosFiltrados(string textoBuscado)
        {
            string idEspecialidad = ddlFiltrarEspecialidad.SelectedValue;

            if (idEspecialidad != "")
            {
                gvMedicos.DataSource = negocio.filtrarPorEspecialidad(textoBuscado, idEspecialidad);
            }
            else if (textoBuscado != "")
            {
                gvMedicos.DataSource = negocio.buscarMedicos(textoBuscado);
            }
            else
            {
                gvMedicos.DataSource = negocio.getTabla();
            }

            gvMedicos.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            ddlFiltrarEspecialidad.SelectedIndex = 0;
            gvMedicos.PageIndex = 0;
            gvMedicos.SelectedIndex = -1;
            MostrarMedicosFiltrados(txtBuscar.Text.Trim());
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            gvMedicos.SelectedIndex = -1;
            MostrarMedicosFiltrados(txtBuscar.Text.Trim());
        }

        protected void gvMedicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            gvMedicos.SelectedIndex = -1;
            MostrarMedicosFiltrados(txtBuscar.Text.Trim());
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) {
                return;
            }

            lblMensaje.Text = string.Empty;
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (txtContraseña.Text.Trim() != txtRepetirContraseña.Text.Trim())
            {
                lblMensaje.Text = "Las contraseñas no coinciden.";
                return;
            }

            if (!ValidarHorarios()) { 
                return;
            }

            Medico medicoNuevo = ConstruirMedicoDesdeFormulario();

            NegocioMedico.ResultadoAlta resultado = negocio.agregarMedico(medicoNuevo);/*el medico que se intenta
                                                                                       agregar a la base, devuelve
                                                                                       1 de las opciones del enum*/

            if (resultado == NegocioMedico.ResultadoAlta.UsuarioRepetido)
            {
                lblMensaje.Text = "El nombre de usuario ya existe.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoAlta.LegajoRepetido)
            {
                lblMensaje.Text = "El legajo ingresado ya existe.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoAlta.DniRepetido)
            {
                lblMensaje.Text = "El DNI ingresado ya existe.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoAlta.MedicoDadoDeBaja)
            {
                lblMensaje.Text = "El DNI o el legajo ingresado pertenece a un médico dado de baja.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoAlta.ErrorAlGuardar)
            {
                lblMensaje.Text = "No se pudo agregar el médico en la base de datos.";
                return;
            }

            MostrarMedicosFiltrados(txtBuscar.Text.Trim());

            bool reactivado = resultado == NegocioMedico.ResultadoAlta.Reactivado;

            if (GuardarHorarios(txtLegajo.Text.Trim(), reactivado))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = reactivado ? "Médico reactivado correctamente" : "Se agregó correctamente en la base de datos.";
                LimpiarControles();
            }
            else
            {
                lblMensaje.Text = reactivado ? "El médico se reactivó, pero no se pudieron guardar todos los horarios." : "El médico se agregó, pero no se pudieron guardar todos los horarios.";
            }
        }

        private Medico ConstruirMedicoDesdeFormulario()
        {
            Medico m = new Medico();

            m.setLegajo(txtLegajo.Text.Trim());
            m.setDni(txtDNI.Text.Trim());
            m.setNombre(txtNombre.Text.Trim());
            m.setApellido(txtApellido.Text.Trim());
            m.setSexo(ddlSexo.SelectedValue);
            m.setNacionalidad(txtNacionalidad.Text.Trim());
            m.setFechaNacimiento(DateTime.Parse(txtFechaNacimiento.Text));
            m.setDireccion(txtDireccion.Text.Trim());
            m.setIdLocalidad(ddlLocalidad.SelectedValue);
            m.setEmail(txtEmail.Text.Trim());
            m.setTelefono(txtTelefono.Text.Trim());
            m.setIdEspecialidad(ddlEspecialidad.SelectedValue);
            m.setUsuario(txtUsuario.Text.Trim());
            m.setClave(txtContraseña.Text.Trim());

            return m;
        }

        // Verifica que el horario de atención cargado sea válido antes de guardar.
        private bool ValidarHorarios()
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            if (!HayDiaDeAtencionSeleccionado())
            {
                lblMensaje.Text = "Seleccione al menos un dia de atención";
                return false;
            }

            TimeSpan horaInicio = TimeSpan.Parse(ddlHoraInicio.SelectedValue);
            TimeSpan horaFin = TimeSpan.Parse(ddlHoraFin.SelectedValue);

            if (!negocio.horarioValido(horaInicio, horaFin))
            {
                lblMensaje.Text = "La hora de fin debe ser mayor a la hora de inicio";
                return false;
            }

            return true;
        }

        // Devuelve true si hay al menos un día tildado en la lista de días de atención.
        private bool HayDiaDeAtencionSeleccionado()
        {
            foreach (ListItem dia in cblDias.Items)
            {
                if (dia.Selected)
                {
                    return true; // con un día tildado alcanza
                }
            }
            return false;
        }

        // Si es una reactivación, se reemplazan los horarios que el médico tenía antes de la baja.
        private bool GuardarHorarios(string legajo, bool reemplazar)
        {
            TimeSpan desde = TimeSpan.Parse(ddlHoraInicio.SelectedValue);
            TimeSpan hasta = TimeSpan.Parse(ddlHoraFin.SelectedValue);

            List<string> dias = new List<string>();

            foreach (ListItem item in cblDias.Items)
            {
                if (item.Selected) { //tildado
                    dias.Add(item.Value);
                }
            }

            if (reemplazar)
            {
                return negocio.modificarHorarios(legajo, dias, desde, hasta);
            }

            int cantidad = negocio.agregarHorarioMedicoEnVariosDias(legajo, dias, desde, hasta);

            return cantidad == dias.Count;/*si la cantidad de dias agregadas es igual a la cantidad de dias
                                          seleccionados las retorna*/
        }

        private void LimpiarControles()
        {
            txtLegajo.Text = string.Empty;
            txtDNI.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtNacionalidad.Text = string.Empty;
            txtFechaNacimiento.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtUsuario.Text = string.Empty;
            txtContraseña.Text = string.Empty;
            txtRepetirContraseña.Text = string.Empty;

            ddlSexo.SelectedIndex = 0;
            ddlProvincia.SelectedIndex = 0;
            ddlEspecialidad.SelectedIndex = 0;      
            ddlHoraInicio.SelectedIndex = 0;
            ddlHoraFin.SelectedIndex = 0;

            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad...", ""));

            cblDias.ClearSelection();
        }

        protected void gvMedicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMensajeUsuario.Text = string.Empty;

            // Toma el legajo de la fila seleccionada; con él se buscan los datos completos del médico en la base.
            string legajo = ((Label)gvMedicos.SelectedRow.FindControl("lblItLegajo")).Text;
            DataTable tabla = negocio.getMedico(legajo);
            if (tabla.Rows.Count == 0)
            {
                return;
            }

            DataRow fila = tabla.Rows[0];
            txtLegajo.Text = fila["Legajo"].ToString().Trim();
            txtDNI.Text = fila["Dni"].ToString().Trim();
            txtNombre.Text = fila["Nombre"].ToString();
            txtApellido.Text = fila["Apellido"].ToString();
            ddlSexo.SelectedValue = fila["Sexo"].ToString();
            txtNacionalidad.Text = fila["Nacionalidad"].ToString();
            txtFechaNacimiento.Text = ((DateTime)fila["FechaNacimiento"]).ToString("yyyy-MM-dd");
            txtDireccion.Text = fila["Direccion"].ToString();
            txtEmail.Text = fila["Email"].ToString();
            txtTelefono.Text = fila["Telefono"].ToString();
            ddlEspecialidad.SelectedValue = fila["IdEspecialidad"].ToString();

            ddlProvincia.SelectedValue = fila["IdProvincia"].ToString();
            ddlProvincia_SelectedIndexChanged(ddlProvincia, EventArgs.Empty);
            ddlLocalidad.SelectedValue = fila["IdLocalidad"].ToString();

            cblDias.ClearSelection();
            DataTable horarios = negocio.getHorarios(legajo);
            foreach (DataRow h in horarios.Rows)// tilda las casillas que el médico atiende
            {
                ListItem dia = cblDias.Items.FindByValue(h["Dia"].ToString());
                if (dia != null)
                {
                    dia.Selected = true;
                }
            }
            if (horarios.Rows.Count > 0)
            {
                ddlHoraInicio.SelectedValue = ((TimeSpan)horarios.Rows[0]["HoraDesde"]).ToString(@"hh\:mm");//establece la hora en donde empieza y termina de trabajar
                ddlHoraFin.SelectedValue = ((TimeSpan)horarios.Rows[0]["HoraHasta"]).ToString(@"hh\:mm");
            }

            ModoModificar(true);
            lblMensaje.Text = string.Empty;

            ViewState["LegajoUsuario"] = legajo;
            lblMedicoUsuario.Text = "Medico seleccionado: " + txtApellido.Text + ", " + txtNombre.Text + " (" + legajo + ")";
            txtUsuarioMod.Text = negocio.getUsuario(legajo);
            txtClaveMod.Text = string.Empty;
            txtRepetirClaveMod.Text = string.Empty;

            
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid || !ValidarHorarios())
            {
                return;
            }

            Medico m = ConstruirMedicoDesdeFormulario();

            NegocioMedico.ResultadoModificacion resultado = negocio.modificarMedico(m);

            if (resultado == NegocioMedico.ResultadoModificacion.MedicoNoEncontrado)
            {
                lblMensaje.Text = "El médico ya no existe.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoModificacion.DniRepetido)
            {
                lblMensaje.Text = "Ya existe otro médico con ese DNI.";
                return;
            }

            if (resultado == NegocioMedico.ResultadoModificacion.ErrorAlGuardar)
            {
                lblMensaje.Text = "No se pudo modificar el médico en la base de datos.";
                return;
            }

            List<string> dias = new List<string>();
            foreach (ListItem item in cblDias.Items)
            {
                if (item.Selected)
                {
                    dias.Add(item.Value);
                }
            }

            TimeSpan desde = TimeSpan.Parse(ddlHoraInicio.SelectedValue);
            TimeSpan hasta = TimeSpan.Parse(ddlHoraFin.SelectedValue);

            if (negocio.modificarHorarios(m.getLegajo(), dias, desde, hasta))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "El médico se modificó correctamente";
            }
            else
            {
                lblMensaje.Text = "Se modificaron los datos, pero no los horarios";
            }

            LimpiarControles();
            ModoModificar(false);
            gvMedicos.SelectedIndex = -1;//Deselecciona la fila (no existe fila -1)
            MostrarMedicosFiltrados(txtBuscar.Text.Trim());
        }

        // Al modificar no se cambian legajo, usuario ni contraseña, por eso no se validan.
        private void ModoModificar(bool modificando)
        {
            txtLegajo.Enabled = !modificando;
            rfvLegajo.Enabled = !modificando;
            revLegajo.Enabled = !modificando;
            rfvUsuario.Enabled = !modificando;
            rfvContraseña.Enabled = !modificando;
            rfvContraseña0.Enabled = !modificando;
            btnGuardar.Visible = !modificando;
            btnModificar.Visible = modificando;
            pnlUsuarioNuevo.Visible = !modificando; // el usuario de un médico existente se cambia en "Modificar usuario y contraseña"
        }

        protected void gvMedicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow fila = gvMedicos.Rows[e.RowIndex];

            string legajo = ((Label)fila.FindControl("lblItLegajo")).Text.Trim();

            bool baja = negocio.bajaMedico(legajo);

            // Si el médico eliminado estaba seleccionado para modificar, se limpia el formulario
            if (ViewState["LegajoUsuario"] != null && ViewState["LegajoUsuario"].ToString().Trim() == legajo)
            {
                LimpiarControles();
                ModoModificar(false);
                ViewState["LegajoUsuario"] = null;
                lblMedicoUsuario.Text = "Seleccione un médico en la grilla para modificar su usuario";
            }

            if (baja)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se eliminó correctamente el médico";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo eliminar el médico";
            }

            gvMedicos.SelectedIndex = -1;
            MostrarMedicosFiltrados(txtBuscar.Text.Trim());

            if (gvMedicos.Rows.Count == 0 && gvMedicos.PageIndex > 0)
            {
                gvMedicos.PageIndex--;/*solo baja una pagina porque es lo maximo que puede pasar con la
                                        eliminacion de 1 medico*/
                MostrarMedicosFiltrados(txtBuscar.Text.Trim());
            }
        }

        protected void btnModificarUsuario_Click(object sender, EventArgs e)
        {
            lblMensajeUsuario.ForeColor = System.Drawing.Color.Red;
            lblMensajeUsuario.Text = string.Empty;

            if (!Page.IsValid)
            {
                return;
            }

            if (txtClaveMod.Text.Trim() != txtRepetirClaveMod.Text.Trim())
            {
                lblMensajeUsuario.Text = "Las contraseñas no coinciden";
                return;
            }

            if (ViewState["LegajoUsuario"] == null)
            {
                lblMensajeUsuario.Text = "Seleccione un médico de la grilla";
                return;
            }

            string legajo = ViewState["LegajoUsuario"].ToString();
            NegocioMedico.ResultadoModificacionUsuario resultado = negocio.modificarUsuario(legajo, txtUsuarioMod.Text.Trim(), txtClaveMod.Text.Trim());

            if (resultado == NegocioMedico.ResultadoModificacionUsuario.UsuarioRepetido)
            {
                lblMensajeUsuario.Text = "El nombre de usuario ya existe.";
                return;
            }

            if (resultado != NegocioMedico.ResultadoModificacionUsuario.Modificado)
            {
                lblMensajeUsuario.Text = "No se pudo modificar el usuario";
                return;
            }

            lblMensajeUsuario.ForeColor = System.Drawing.Color.Green;
            lblMensajeUsuario.Text = "El usuario y la contraseña se modificaron correctamente";

            txtUsuarioMod.Text = negocio.getUsuario(legajo);
            txtClaveMod.Text = string.Empty;
            txtRepetirClaveMod.Text = string.Empty;
            lblMedicoUsuario.Text = "Seleccione un médico en la grilla para modificar su usuario";
            ViewState["LegajoUsuario"] = null;
        }//Daina es capaz de leer esto :3
    }
}
