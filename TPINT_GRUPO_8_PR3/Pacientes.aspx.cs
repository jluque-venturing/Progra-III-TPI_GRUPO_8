using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace TPINT_GRUPO_8_PR3
{
    public partial class Pacientes : System.Web.UI.Page
    {
        private NegocioPaciente negocio = new NegocioPaciente();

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
                CargarPacientes("");
                CargarProvincias();
                CargarFiltroProvincias();
               
            }
        }

        protected void lbtnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session["usuario"] = null;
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

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            // Si hay un paciente seleccionado, el DNI (clave) sale del estado guardado y no del TextBox deshabilitado
            bool modificando = ViewState["DniSeleccionado"] != null;

            DateTime fechaNacimiento;
            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ingrese una fecha de nacimiento válida";
                return;
            }

            Paciente p = new Paciente();
            p.setDni(modificando ? ViewState["DniSeleccionado"].ToString() : txtDni.Text.Trim());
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

            if (negocio.agregarPaciente(p))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se agregó correctamente";
                LimpiarControles();
                CargarPacientes(txtBuscar.Text.Trim());
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "Ya existe un paciente con ese DNI";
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

            txtDni.Enabled = true;

            // Se sale del modo "paciente seleccionado": Guardar vuelve a insertar
            ViewState["DniSeleccionado"] = null;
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
            gvPacientes.PageIndex = 0;
            CargarPacientes(txtBuscar.Text.Trim());
        }

        protected void gvPacientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvPacientes.PageIndex = e.NewPageIndex;
            CargarPacientes(txtBuscar.Text.Trim());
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

            // La grilla muestra dd/MM/yyyy, pero un TextBox con TextMode="Date" requiere yyyy-MM-dd
            string fechaGrilla = ((Label)fila.FindControl("lblFechaNacimiento")).Text;
            DateTime fecha;
            if (DateTime.TryParseExact(fechaGrilla, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                txtFechaNacimiento.Text = fecha.ToString("yyyy-MM-dd");
            }

            // La grilla solo tiene los nombres, por eso se busca el ítem por texto
            SeleccionarPorTexto(ddlProvincia, ((Label)fila.FindControl("lblProvincia")).Text);
            ddlProvincia_SelectedIndexChanged(ddlProvincia, EventArgs.Empty);
            SeleccionarPorTexto(ddlLocalidad, ((Label)fila.FindControl("lblLocalidad")).Text);

            // El DNI es la clave, por eso no se puede modificar.
            // Mientras haya un paciente seleccionado, Guardar modifica en lugar de insertar.
            txtDni.Enabled = false;
            ViewState["DniSeleccionado"] = txtDni.Text.Trim();
            btnGuardar.Text = "Modificar";
            lblMensaje.Text = "";
        }

        protected void gvPacientes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvPacientes.EditIndex = e.NewEditIndex;
            CargarPacientes(txtBuscar.Text.Trim());
        }

        protected void gvPacientes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
            {
                DropDownList ddlProvinciaEditar = (DropDownList)e.Row.FindControl("ddlProvinciaEditar");
                DropDownList ddlLocalidadEditar = (DropDownList)e.Row.FindControl("ddlLocalidadEditar");

                string provinciaActual = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Provincia"));
                string localidadActual = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Localidad"));

                ddlProvinciaEditar.DataSource = negocio.getTablaProvincias();
                ddlProvinciaEditar.DataTextField = "Nombre";
                ddlProvinciaEditar.DataValueField = "IdProvincia";
                ddlProvinciaEditar.DataBind();

                ddlProvinciaEditar.Items.Insert(0, new ListItem("Seleccione una provincia...", ""));

                ListItem provincia = ddlProvinciaEditar.Items.FindByText(provinciaActual);

                if (provincia != null)
                {
                    provincia.Selected = true;
                }

                cargarLocalidadesEdicion(ddlLocalidadEditar, ddlProvinciaEditar.SelectedValue, localidadActual);

                    
            }
        }
        private void cargarLocalidadesEdicion(DropDownList ddlLocalidad, string idProvincia, string localidadActual)
        {
            ddlLocalidad.Items.Clear();

            if (!string.IsNullOrEmpty(idProvincia))
            {

                ddlLocalidad.DataSource = negocio.getTablaLocalidades(idProvincia);
                ddlLocalidad.DataTextField = "Nombre";
                ddlLocalidad.DataValueField = "idLocalidad";
                ddlLocalidad.DataBind();
            }

            ddlLocalidad.Items.Insert(0, new ListItem("Seleccione una localidad", ""));
            ListItem localidad = ddlLocalidad.Items.FindByText(localidadActual);

            if (localidad != null)
            {
                localidad.Selected = true;
            }

        }


        protected void ddlProvinciaEditar_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlProvinciaEditar = (DropDownList)sender;

            GridViewRow fila = (GridViewRow)ddlProvinciaEditar.NamingContainer;

            DropDownList ddlLocalidadEditar = (DropDownList)fila.FindControl("ddlLocalidadEditar");

            cargarLocalidadesEdicion(ddlLocalidadEditar, ddlProvinciaEditar.SelectedValue, "");

            gvPacientes.EditIndex = fila.RowIndex;
        }

        protected void gvPacientes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvPacientes.EditIndex = -1;
            CargarPacientes(txtBuscar.Text.Trim());
        }

        protected void gvPacientes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblMensaje.ForeColor = System.Drawing.Color.Red;

            Page.Validate("EditarPaciente");
            if (!Page.IsValid)
            {
                e.Cancel = true;
                return;
            }

            GridViewRow fila = gvPacientes.Rows[e.RowIndex];

            Paciente p = new Paciente();

            Label lblDni = (Label)fila.FindControl("lblDniEditar");
            p.setDni(lblDni.Text);

            TextBox txtNombre = (TextBox)fila.FindControl("txtNombreEditar");
            p.setNombre(txtNombre.Text.Trim());

            TextBox txtApellido = (TextBox)fila.FindControl("txtApellidoEditar");
            p.setApellido(txtApellido.Text.Trim());

            DropDownList ddlSexo = (DropDownList)fila.FindControl("ddlSexoEditar");
            p.setSexo(ddlSexo.SelectedValue);

            TextBox txtNacionalidad = (TextBox)fila.FindControl("txtNacionalidadEditar");
            p.setNacionalidad(txtNacionalidad.Text.Trim());

            TextBox txtFechaNacimiento = (TextBox)fila.FindControl("txtFechaNacimientoEditar");
            DateTime fechaNacimiento;
            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento))
            {
                lblMensaje.Text = "Ingrese una fecha de nacimiento válida";
                e.Cancel = true;
                return;
            }
            p.setFechaNacimiento(fechaNacimiento);

            TextBox txtDireccion = (TextBox)fila.FindControl("txtDireccionEditar");
            p.setDireccion(txtDireccion.Text.Trim());

            TextBox txtEmail = (TextBox)fila.FindControl("txtEmailEditar");
            p.setEmail(txtEmail.Text.Trim());

            TextBox txtTelefono = (TextBox)fila.FindControl("txtTelefonoEditar");
            p.setTelefono(txtTelefono.Text.Trim());

            DropDownList ddlProvinciaEditar = (DropDownList)fila.FindControl("ddlProvinciaEditar");
            DropDownList ddlLocalidadEditar = (DropDownList)fila.FindControl("ddlLocalidadEditar");

            string idLocalidad = ddlLocalidadEditar.SelectedValue;

            if (string.IsNullOrEmpty(idLocalidad))
            {
                lblMensaje.Text = "Debe seleccionar una localidad";
                e.Cancel = true;
                return;
            }

            // Nunca se guardan campos vacíos
            if (string.IsNullOrWhiteSpace(p.getNombre()) || string.IsNullOrWhiteSpace(p.getApellido()) ||
                string.IsNullOrWhiteSpace(p.getNacionalidad()) || string.IsNullOrWhiteSpace(p.getDireccion()) ||
                string.IsNullOrWhiteSpace(p.getEmail()) || string.IsNullOrWhiteSpace(p.getTelefono()))
            {
                lblMensaje.Text = "Todos los campos son obligatorios";
                e.Cancel = true;
                return;
            }

            p.setIdLocalidad(idLocalidad);

            if (negocio.modificarPaciente(p))
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = "Se modificó correctamente el paciente";
                LimpiarControles();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = "No se pudo modificar el paciente";
            }

            gvPacientes.EditIndex = -1;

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

            gvPacientes.EditIndex = -1;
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

    }
}
