using System;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Usuarios : System.Web.UI.Page
    {
        private readonly UsuarioMantenimientoBLL _usuarioBLL = new UsuarioMantenimientoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            // Solo los administradores pueden entrar a esta pagina (tambien en cada postback).
            Usuario actual = UsuarioActual();
            if (actual == null || !actual.EsAdministrador)
            {
                Response.Redirect("Panel.aspx?acceso=denegado");
                return;
            }

            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }

        private Usuario UsuarioActual()
        {
            return Session["UsuarioLogueado"] as Usuario;
        }

        private void CargarUsuarios()
        {
            try
            {
                gvUsuarios.DataSource = _usuarioBLL.Listar();
                gvUsuarios.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de usuarios. Verifique la conexión con la base de datos.", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario
            {
                UsuarioID = int.Parse(hfUsuarioID.Value),
                Nombre = txtNombre.Text,
                CorreoElectronico = txtCorreo.Text,
                Telefono = txtTelefono.Text,
                Rol = ddlRol.SelectedValue
            };

            string mensaje;
            bool ok = _usuarioBLL.Guardar(usuario, txtClave.Text, UsuarioActual(), out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarUsuarios();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int usuarioID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out usuarioID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Usuario usuario = _usuarioBLL.Listar().FirstOrDefault(u => u.UsuarioID == usuarioID);
                if (usuario != null)
                {
                    hfUsuarioID.Value = usuario.UsuarioID.ToString();
                    txtNombre.Text = usuario.Nombre;
                    txtCorreo.Text = usuario.CorreoElectronico;
                    txtTelefono.Text = usuario.Telefono;
                    txtClave.Text = string.Empty;
                    ddlRol.SelectedValue = ddlRol.Items.FindByValue(usuario.Rol) != null ? usuario.Rol : Usuario.RolUsuario;

                    // Un administrador no puede cambiarse a si mismo el rol.
                    Usuario propio = UsuarioActual();
                    ddlRol.Enabled = propio == null || propio.UsuarioID != usuario.UsuarioID;

                    lblTituloForm.Text = "Editar usuario";
                    lblAyudaClave.Text = "Dejar vacía para conservar la contraseña actual.";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _usuarioBLL.Eliminar(usuarioID, UsuarioActual(), out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarUsuarios();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfUsuarioID.Value = "0";
            txtNombre.Text = string.Empty;
            txtCorreo.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtClave.Text = string.Empty;
            ddlRol.SelectedValue = Usuario.RolUsuario;
            ddlRol.Enabled = true;
            lblTituloForm.Text = "Nuevo usuario";
            lblAyudaClave.Text = "Obligatoria para el nuevo usuario.";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
