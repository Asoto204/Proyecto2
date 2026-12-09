using System;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Tecnicos : System.Web.UI.Page
    {
        private readonly TecnicoBLL _tecnicoBLL = new TecnicoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarTecnicos();
            }
        }

        private void CargarTecnicos()
        {
            try
            {
                gvTecnicos.DataSource = _tecnicoBLL.Listar();
                gvTecnicos.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de técnicos. Verifique la conexión con la base de datos.", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Tecnico tecnico = new Tecnico
            {
                TecnicoID = int.Parse(hfTecnicoID.Value),
                Nombre = txtNombre.Text,
                Especialidad = txtEspecialidad.Text
            };

            string mensaje;
            bool ok = _tecnicoBLL.Guardar(tecnico, out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarTecnicos();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvTecnicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int tecnicoID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out tecnicoID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Tecnico tecnico = _tecnicoBLL.Listar().FirstOrDefault(t => t.TecnicoID == tecnicoID);
                if (tecnico != null)
                {
                    hfTecnicoID.Value = tecnico.TecnicoID.ToString();
                    txtNombre.Text = tecnico.Nombre;
                    txtEspecialidad.Text = tecnico.Especialidad;
                    lblTituloForm.Text = "Editar técnico";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _tecnicoBLL.Eliminar(tecnicoID, out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarTecnicos();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfTecnicoID.Value = "0";
            txtNombre.Text = string.Empty;
            txtEspecialidad.Text = string.Empty;
            lblTituloForm.Text = "Nuevo técnico";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
