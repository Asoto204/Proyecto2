using System;
using System.Web;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Login : System.Web.UI.Page
    {
        private const string CookieCorreo = "UltimoCorreo";
        private readonly UsuarioBLL _usuarioBLL = new UsuarioBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            // Si ya hay una sesión iniciada, no tiene sentido mostrar el login otra vez.
            if (Session["UsuarioLogueado"] != null)
            {
                Response.Redirect("Panel.aspx");
                return;
            }

            lblMensaje.Text = string.Empty;

            // "Recordar mi correo": se rellena el correo guardado en la última sesión.
            HttpCookie cookie = Request.Cookies[CookieCorreo];
            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                txtCorreo.Text = HttpUtility.UrlDecode(cookie.Value);
                chkRecordar.Checked = true;
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string clave = txtClave.Text;

            string mensajeError;
            Usuario usuarioAutenticado = _usuarioBLL.ValidarLogin(correo, clave, out mensajeError);

            if (usuarioAutenticado == null)
            {
                MostrarMensaje(mensajeError, false);
                return;
            }

            GuardarCookieCorreo(correo, chkRecordar.Checked);

            Session["UsuarioLogueado"] = usuarioAutenticado;
            Session["UsuarioNombre"] = usuarioAutenticado.Nombre;

            Response.Redirect("Panel.aspx");
        }

        protected void lnkOlvido_Click(object sender, EventArgs e)
        {
            MostrarMensaje("Para restablecer tu contraseña, comunícate con un administrador del sistema.", true);
        }

        // Solo se recuerda el correo, nunca la contraseña.
        private void GuardarCookieCorreo(string correo, bool recordar)
        {
            HttpCookie cookie = new HttpCookie(CookieCorreo);
            cookie.HttpOnly = true;

            if (recordar)
            {
                cookie.Value = HttpUtility.UrlEncode(correo);
                cookie.Expires = DateTime.Now.AddDays(30);
            }
            else
            {
                cookie.Value = string.Empty;
                cookie.Expires = DateTime.Now.AddDays(-1);
            }

            Response.Cookies.Add(cookie);
        }

        private void MostrarMensaje(string mensaje, bool informativo)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = informativo
                ? "alert alert-info text-center mt-3 mb-0"
                : "alert alert-danger text-center mt-3 mb-0";
        }
    }
}
