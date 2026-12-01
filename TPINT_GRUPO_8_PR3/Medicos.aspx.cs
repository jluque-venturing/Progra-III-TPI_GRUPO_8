using Entidades;
using Negocio;
using System;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Web.Hosting;
using System.EnterpriseServices;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Medicos : System.Web.UI.Page
    {
        private NegocioMedico negocio = new NegocioMedico();
        // Las provincias y localidades están en NegocioPaciente; se reutilizan acá para no duplicarlas.
        private NegocioPaciente negocioPaciente = new NegocioPaciente();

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

            lblUsuarioLogueado.Text = u.Nombre + " " + u.Apellido;

            if (!IsPostBack)
            {
                CargarEspecialidades();
                CargarProvincias();
                CargarMedicos("");
            }
        }

        private void CargarEspecialidades()
        {
            NegocioEspecialidad negocioEspecialidad = new NegocioEspecialidad();
            ddlFiltrarEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlFiltrarEspecialidad.DataTextField = "Nombre";
            ddlFiltrarEspecialidad.DataValueField = "IdEspecialidad";
            ddlFiltrarEspecialidad.DataBind();

            ddlEspecialidad.DataSource = negocioEspecialidad.getTabla();
            ddlEspecialidad.DataTextField = "Nombre";
            ddlEspecialidad.DataValueField = "IdEspecialidad";
            ddlEspecialidad.DataBind();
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
            ddlLocalidad.Items.Clear();

            if (!string.IsNullOrEmpty(ddlProvincia.SelectedValue))
            {
                ddlLocalidad.DataSource = negocioPaciente.getTablaLocalidades(ddlProvincia.SelectedValue);
                ddlLocalidad.DataTextField = "Nombre";
                ddlLocalidad.DataValueField = "IdLocalidad";
                ddlLocalidad.DataBind();
            }

            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad...", ""));
        }

        private void CargarMedicos(string filtro)
        {
            string idEspecialidad = ddlFiltrarEspecialidad.SelectedValue;

            if (idEspecialidad != "")
            {
                gvMedicos.DataSource = negocio.filtrarPorEspecialidad(filtro, idEspecialidad);
            }
            else if (string.IsNullOrWhiteSpace(filtro))
            {
                gvMedicos.DataSource = negocio.getTabla();
            }
            else
            {
                gvMedicos.DataSource = negocio.buscarMedicos(filtro);
            }

            gvMedicos.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            CargarMedicos(txtBuscar.Text.Trim());
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvMedicos.PageIndex = 0;
            CargarMedicos(txtBuscar.Text.Trim());
        }

        protected void gvMedicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMedicos.PageIndex = e.NewPageIndex;
            CargarMedicos(txtBuscar.Text.Trim());
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            lblMensaje.Text = string.Empty;

            if (!ValidarHorarios())
            {
                return;
            }

            Medico m = new Medico();
            m.setLegajo(txtLegajo.Text.Trim());
            m.setDni(txtDNI.Text.Trim());
            m.setNombre(txtNombre.Text.Trim());
            m.setApellido(txtApellido.Text.Trim());
            m.setSexo(ddlSexo.SelectedValue);
            m.setNacionalidad(txtNacionalidad.Text.Trim());
            m.setFechaNacimiento(DateTime.Parse(txtFechaNacimiento.Text));
            m.setDireccion(txtDireccion.Text.Trim());
            m.setEmail(txtEmail.Text.Trim());
            m.setTelefono(txtTelefono.Text.Trim());
            m.setIdLocalidad(ddlLocalidad.SelectedValue);
            m.setIdEspecialidad(ddlEspecialidad.SelectedValue);

            if (!negocio.agregarMedico(m))
            {
                lblMensaje.Text = "Ya existe un médico con ese legajo o DNI";
                return;
            }

            if (GuardarHorarios(txtLegajo.Text.Trim()))
            {
                lblMensaje.Text = "Se agregó correctamente en la base de datos";
                LimpiarControles();
            }

            else
            {
                lblMensaje.Text = "No se pudieron guardar todos los horarios";
            }
        }

        private bool ValidarHorarios()
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            bool hayDia = false;

            foreach(ListItem item in cblDias.Items)
            {
                if (item.Selected)
                {
                    hayDia=true;
                    break;
                }
            }

            if (!hayDia)
            {
                lblMensaje.Text = "Seleccione al menos un dia de atención";
                return false;
            }

            TimeSpan desde = TimeSpan.Parse(ddlHoraInicio.SelectedValue);
            TimeSpan hasta = TimeSpan.Parse(ddlHoraFin.SelectedValue);

            if (!negocio.horarioValido(desde, hasta))
            {
                lblMensaje.Text = "La hora de fin debe ser mayor a la hora de inicio";
                return false;
            }

            return true;
        }

        private bool GuardarHorarios(string legajo)
        {
            TimeSpan desde = TimeSpan.Parse(ddlHoraInicio.SelectedValue);
            TimeSpan hasta = TimeSpan.Parse(ddlHoraFin.SelectedValue);

            List<string> dias = new List<string>();

            foreach (ListItem item in cblDias.Items)
            {
                if (item.Selected)
                {
                    dias.Add(item.Value);
                }

            

            }
            int cantidad = negocio.agregarHorarios(legajo, dias, desde, hasta);
            return cantidad == dias.Count;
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

            ddlSexo.SelectedIndex = 0;
            ddlProvincia.SelectedIndex = 0;
            ddlEspecialidad.SelectedIndex = 0;
            ddlHoraInicio.SelectedIndex = 0;
            ddlHoraFin.SelectedIndex = 0;

            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad"));

            cblDias.ClearSelection();
        }


        }

    }
