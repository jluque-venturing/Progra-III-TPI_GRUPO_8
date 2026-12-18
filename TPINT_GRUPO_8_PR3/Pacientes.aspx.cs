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
    public partial class Pacientes : System.Web.UI.Page
    {
        private NegocioPaciente negocio = new NegocioPaciente();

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
                CargarPacientes("");
                CargarProvincias();
                CargarFiltroProvincias();

            }
        }

        private void CargarPacientes(string filtro)
        {
            string idProvincia = ddlFiltroProvincia.SelectedValue;
            string sexo = ddlFiltroSexo.SelectedValue;

            if (string.IsNullOrWhiteSpace(filtro) && idProvincia == "" && sexo == "")
            {
                gvPacientes.DataSource = negocio.getTabla();
            }
            else
            {
                gvPacientes.DataSource = negocio.filtrarPacientes(filtro, idProvincia, sexo);
            }

            gvPacientes.DataBind();
        }

        private void CargarProvincias()
        {
            ddlProvincia.DataSource = negocio.getTablaProvincias();
            ddlProvincia.DataTextField = "Nombre";
            ddlProvincia.DataValueField = "IdProvincia";
            ddlProvincia.DataBind();

            ddlProvincia.Items.Insert(0, new ListItem("Seleccione una provincia...", ""));
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void ddlProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlLocalidad.Items.Clear();

            if (!string.IsNullOrEmpty(ddlProvincia.SelectedValue))
            {
                ddlLocalidad.DataSource = negocio.getTablaLocalidades(ddlProvincia.SelectedValue);
                ddlLocalidad.DataTextField = "Nombre";
                ddlLocalidad.DataValueField = "IdLocalidad";
                ddlLocalidad.DataBind();
            }

            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad...", ""));
        }
        protected void gvPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvPacientes.SelectedRow;

            txtDni.Text = ((Label)fila.FindControl("lblDni")).Text;
            txtNombre.Text = ((Label)fila.FindControl("lblNombre")).Text;
            txtApellido.Text = ((Label)fila.FindControl("lblApellido")).Text;
            txtNacionalidad.Text = ((Label)fila.FindControl("lblNacionalidad")).Text;
            txtDireccion.Text = ((Label)fila.FindControl("lblDireccion")).Text;
            txtEmail.Text = ((Label)fila.FindControl("lblEmail")).Text;
            txtTelefono.Text = ((Label)fila.FindControl("lblTelefono")).Text;

            ddlSexo.SelectedValue = ((Label)fila.FindControl("lblSexo")).Text;

            string fechaGrilla = ((Label)fila.FindControl("lblFechaNacimiento")).Text;
            string[] partesFecha = fechaGrilla.Split('/');   // [0] = dd, [1] = MM, [2] = yyyy
            txtFechaNacimiento.Text = partesFecha[2] + "-" + partesFecha[1] + "-" + partesFecha[0];

            SeleccionarPorTexto(ddlProvincia, ((Label)fila.FindControl("lblProvincia")).Text);
            ddlProvincia_SelectedIndexChanged(ddlProvincia, EventArgs.Empty);
            SeleccionarPorTexto(ddlLocalidad, ((Label)fila.FindControl("lblLocalidad")).Text);

            // El DNI no se puede modificar.
            txtDni.Enabled = false;
            btnGuardar.Text = "Modificar";
            lblMensaje.Text = "";
        }
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
        
            bool modificando = txtDni.Enabled == false;

            DateTime fechaNacimiento = Convert.ToDateTime(txtFechaNacimiento.Text);

            Paciente p = new Paciente();

            p.setDni(txtDni.Text.Trim());
            p.setNombre(txtNombre.Text.Trim());
            p.setApellido(txtApellido.Text.Trim());
            p.setSexo(ddlSexo.SelectedValue);
            p.setNacionalidad(txtNacionalidad.Text.Trim());
            p.setFechaNacimiento(fechaNacimiento);
            p.setDireccion(txtDireccion.Text.Trim());
            p.setEmail(txtEmail.Text.Trim());
            p.setTelefono(txtTelefono.Text.Trim());
            p.setIdProvincia(ddlProvincia.SelectedValue);
            p.setIdLocalidad(ddlLocalidad.SelectedValue);

            if (modificando)
            {
                if (negocio.modificarPaciente(p))
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                    lblMensaje.Text = "Se modificó correctamente el paciente";
                    LimpiarControles();
                    gvPacientes.SelectedIndex = -1;
                    CargarPacientes(txtBuscar.Text.Trim());
                }
                else
                {
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                    lblMensaje.Text = "No se pudo modificar el paciente";
                }

                return;
            }

            NegocioPaciente.ResultadoAlta resultado = negocio.agregarPaciente(p);

            if (resultado == NegocioPaciente.ResultadoAlta.Agregado || resultado == NegocioPaciente.ResultadoAlta.Reactivado)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;

                if (resultado == NegocioPaciente.ResultadoAlta.Reactivado)
                {
                    lblMensaje.Text = "Paciente reactivado correctamente";
                }
                else
                {
                    lblMensaje.Text = "Se agregó correctamente";
                }

                LimpiarControles();
                CargarPacientes(txtBuscar.Text.Trim());
            }
            else if (resultado == NegocioPaciente.ResultadoAlta.DniRepetido)
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ya existe un paciente con ese DNI";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo agregar el paciente";
            }
        }

        private void LimpiarControles()
        {
            txtDni.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            ddlSexo.SelectedIndex = 0;
            txtNacionalidad.Text = "";
            txtFechaNacimiento.Text = "";
            txtDireccion.Text = "";
            txtEmail.Text = "";
            txtTelefono.Text = "";
            ddlProvincia.SelectedIndex = 0;
            ddlLocalidad.Items.Clear();
            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad...", ""));

            // Se sale del modo "paciente seleccionado": Guardar vuelve a insertar
            txtDni.Enabled = true;
            btnGuardar.Text = "Guardar";
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarControles();
            lblMensaje.Text = "";
            gvPacientes.SelectedIndex = -1;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            ddlFiltroProvincia.SelectedIndex = 0;
            ddlFiltroSexo.SelectedIndex = 0;
            gvPacientes.PageIndex = 0;
            CargarPacientes(txtBuscar.Text.Trim());
        }

        protected void gvPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;
            CargarPacientes(txtBuscar.Text.Trim());
        }

        private void SeleccionarPorTexto(DropDownList ddl, string texto)
        {
            ddl.ClearSelection();
            ListItem item = ddl.Items.FindByText(texto);
            if (item != null)
            {
                item.Selected = true;
            }
        }

        protected void gvPacientes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow fila = gvPacientes.Rows[e.RowIndex];

            string dni = ((Label)fila.FindControl("lblDni")).Text.Trim();

            if (negocio.bajaPaciente(dni))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se eliminó correctamente el paciente";
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo eliminar el paciente";
            }

            CargarPacientes(txtBuscar.Text.Trim());

            if (gvPacientes.Rows.Count == 0 && gvPacientes.PageIndex > 0)
            {
                gvPacientes.PageIndex--;
                CargarPacientes(txtBuscar.Text.Trim());
            }
        }

        private void CargarFiltroProvincias()
        {
            ddlFiltroProvincia.DataSource = negocio.getTablaProvincias();
            ddlFiltroProvincia.DataTextField = "Nombre";
            ddlFiltroProvincia.DataValueField = "idProvincia";
            ddlFiltroProvincia.DataBind();

            ddlFiltroProvincia.Items.Insert(0, new ListItem("Todas las provincias", ""));
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvPacientes.PageIndex = 0;
            CargarPacientes(txtBuscar.Text.Trim());
        }
        //Daina es capaz de leer esto :3
    }
}
