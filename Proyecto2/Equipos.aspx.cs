using System;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Equipos : System.Web.UI.Page
    {
        private readonly EquipoBLL _equipoBLL = new EquipoBLL();
        private readonly UsuarioMantenimientoBLL _usuarioBLL = new UsuarioMantenimientoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarUsuarios(null);
                CargarEquipos();
            }
        }

        private void CargarEquipos()
        {
            try
            {
                gvEquipos.DataSource = _equipoBLL.Listar();
                gvEquipos.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de equipos. Verifique la conexión con la base de datos.", false);
            }
        }

        // Llena la lista con los usuarios activos. Si el equipo que se edita pertenece a un
        // usuario que ya fue eliminado (inactivo), se agrega a la lista para no perder su dueño.
        private void CargarUsuarios(Equipo equipoEnEdicion)
        {
            ddlUsuario.Items.Clear();
            ddlUsuario.Items.Add(new ListItem("— Seleccione un usuario —", "0"));

            try
            {
                foreach (Usuario u in _usuarioBLL.Listar().OrderBy(x => x.Nombre))
                {
                    ddlUsuario.Items.Add(new ListItem(u.Nombre, u.UsuarioID.ToString()));
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de usuarios. Verifique la conexión con la base de datos.", false);
            }

            if (equipoEnEdicion != null && ddlUsuario.Items.FindByValue(equipoEnEdicion.UsuarioID.ToString()) == null)
            {
                ddlUsuario.Items.Add(new ListItem(equipoEnEdicion.NombreUsuario + " (inactivo)", equipoEnEdicion.UsuarioID.ToString()));
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int usuarioID;
            int.TryParse(ddlUsuario.SelectedValue, out usuarioID);

            Equipo equipo = new Equipo
            {
                EquipoID = int.Parse(hfEquipoID.Value),
                TipoEquipo = txtTipoEquipo.Text,
                Modelo = txtModelo.Text,
                UsuarioID = usuarioID
            };

            string mensaje;
            bool ok = _equipoBLL.Guardar(equipo, out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarEquipos();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvEquipos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int equipoID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out equipoID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Equipo equipo = _equipoBLL.Listar().FirstOrDefault(x => x.EquipoID == equipoID);
                if (equipo != null)
                {
                    CargarUsuarios(equipo);
                    hfEquipoID.Value = equipo.EquipoID.ToString();
                    txtTipoEquipo.Text = equipo.TipoEquipo;
                    txtModelo.Text = equipo.Modelo;
                    ddlUsuario.SelectedValue = equipo.UsuarioID.ToString();
                    lblTituloForm.Text = "Editar equipo";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _equipoBLL.Eliminar(equipoID, out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarEquipos();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfEquipoID.Value = "0";
            txtTipoEquipo.Text = string.Empty;
            txtModelo.Text = string.Empty;
            CargarUsuarios(null);
            lblTituloForm.Text = "Nuevo equipo";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
