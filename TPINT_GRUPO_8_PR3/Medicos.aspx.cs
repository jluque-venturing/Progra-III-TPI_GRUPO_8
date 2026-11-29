using Entidades;
using Negocio;
using System;
using System.Web.UI.WebControls;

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
    }
}