using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        private const string FormatoFecha = "yyyy-MM-dd";

        private readonly ReparacionBLL _reparacionBLL = new ReparacionBLL();
        private readonly EquipoBLL _equipoBLL = new EquipoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarEquipos();
                CargarEstados(null);
                txtFecha.Text = DateTime.Today.ToString(FormatoFecha, CultureInfo.InvariantCulture);
                CargarReparaciones();
            }
        }

        private void CargarReparaciones()
        {
            try
            {
                gvReparaciones.DataSource = _reparacionBLL.Listar();
                gvReparaciones.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de reparaciones. Verifique la conexión con la base de datos.", false);
            }
        }

        // Lista de equipos: "Laptop - Dell Inspiron (Nombre del dueño)".
        private void CargarEquipos()
        {
            ddlEquipo.Items.Clear();
            ddlEquipo.Items.Add(new ListItem("— Seleccione un equipo —", "0"));

            try
            {
                foreach (Equipo eq in _equipoBLL.Listar().OrderByDescending(x => x.EquipoID))
                {
                    ddlEquipo.Items.Add(new ListItem(
                        eq.TipoEquipo + " - " + eq.Modelo + " (" + eq.NombreUsuario + ")",
                        eq.EquipoID.ToString()));
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de equipos. Verifique la conexión con la base de datos.", false);
            }
        }

        // Si la reparacion que se edita tiene un estado que no esta en la lista fija
        // (por ejemplo, uno escrito a mano en la base de datos), se agrega para no perderlo.
        private void CargarEstados(string estadoActual)
        {
            ddlEstado.Items.Clear();
            foreach (string estado in Reparacion.EstadosPermitidos)
            {
                ddlEstado.Items.Add(new ListItem(estado, estado));
            }

            if (!string.IsNullOrEmpty(estadoActual) && ddlEstado.Items.FindByValue(estadoActual) == null)
            {
                ddlEstado.Items.Add(new ListItem(estadoActual, estadoActual));
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int equipoID;
            int.TryParse(ddlEquipo.SelectedValue, out equipoID);

            DateTime fecha;
            if (!DateTime.TryParseExact(txtFecha.Text, FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                fecha = DateTime.MinValue; // el negocio lo rechaza con un mensaje claro
            }

            Reparacion reparacion = new Reparacion
            {
                ReparacionID = int.Parse(hfReparacionID.Value),
                EquipoID = equipoID,
                FechaSolicitud = fecha,
                Estado = ddlEstado.SelectedValue
            };

            string mensaje;
            bool ok = _reparacionBLL.Guardar(reparacion, out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarReparaciones();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvReparaciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int reparacionID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out reparacionID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Reparacion reparacion = _reparacionBLL.Listar().FirstOrDefault(x => x.ReparacionID == reparacionID);
                if (reparacion != null)
                {
                    CargarEquipos();
                    CargarEstados(reparacion.Estado);
                    hfReparacionID.Value = reparacion.ReparacionID.ToString();
                    ddlEquipo.SelectedValue = reparacion.EquipoID.ToString();
                    txtFecha.Text = reparacion.FechaSolicitud.ToString(FormatoFecha, CultureInfo.InvariantCulture);
                    ddlEstado.SelectedValue = reparacion.Estado;
                    lblTituloForm.Text = "Editar reparación";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _reparacionBLL.Eliminar(reparacionID, out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarReparaciones();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfReparacionID.Value = "0";
            CargarEquipos();
            CargarEstados(null);
            txtFecha.Text = DateTime.Today.ToString(FormatoFecha, CultureInfo.InvariantCulture);
            lblTituloForm.Text = "Nueva reparación";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
