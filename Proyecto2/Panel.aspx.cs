using System;
using System.Web;
using Proyecto2.Entidades;

namespace Proyecto2
{
    public partial class Panel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            Usuario usuario = Session["UsuarioLogueado"] as Usuario;

            // Solo los administradores ven el acceso al modulo de Usuarios.
            bool esAdministrador = usuario != null && usuario.EsAdministrador;
            phUsuariosAdmin.Visible = esAdministrador;
            phUsuariosBloqueado.Visible = !esAdministrador;

            if (!IsPostBack)
            {
                string nombre = usuario != null ? usuario.Nombre : (Session["UsuarioNombre"]?.ToString() ?? "Usuario");
                string rol = usuario != null && !string.IsNullOrEmpty(usuario.Rol) ? usuario.Rol : Usuario.RolUsuario;

                // El nombre se codifica para que un nombre con codigo HTML no se ejecute en la pagina.
                lblBienvenida.Text = $"Sesión iniciada como: <strong>{HttpUtility.HtmlEncode(nombre)}</strong> ({HttpUtility.HtmlEncode(rol)})";

                if (string.Equals(Request.QueryString["acceso"], "denegado", StringComparison.OrdinalIgnoreCase))
                {
                    lblAviso.Text = "No tiene permisos para acceder a esa sección. Solo los administradores pueden administrar usuarios.";
                }
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
