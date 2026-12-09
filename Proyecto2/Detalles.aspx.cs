using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Detalles : System.Web.UI.Page
    {
        private const string FormatoFecha = "yyyy-MM-dd";

        private readonly DetalleReparacionBLL _detalleBLL = new DetalleReparacionBLL();
        private readonly ReparacionBLL _reparacionBLL = new ReparacionBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UsuarioLogueado"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarReparaciones();
                CargarDetalles();
            }
        }

        private void CargarDetalles()
        {
            try
            {
                List<DetalleReparacion> lista = _detalleBLL.Listar();

                // La tabla muestra la reparacion como "#3 - Laptop - Dell Inspiron".
                Dictionary<int, string> textos = _reparacionBLL.Listar()
                    .ToDictionary(r => r.ReparacionID, r => "#" + r.ReparacionID + " - " + r.NombreEquipo);

                foreach (DetalleReparacion d in lista)
                {
                    string texto;
                    d.ReparacionTexto = textos.TryGetValue(d.ReparacionID, out texto) ? texto : "#" + d.ReparacionID;
                }

                gvDetalles.DataSource = lista;
                gvDetalles.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de detalles. Verifique la conexión con la base de datos.", false);
            }
        }

        // Lista de reparaciones: "#3 - Laptop - Dell Inspiron (Pendiente)".
        private void CargarReparaciones()
        {
            ddlReparacion.Items.Clear();
            ddlReparacion.Items.Add(new ListItem("— Seleccione una reparación —", "0"));

            try
            {
                foreach (Reparacion r in _reparacionBLL.Listar().OrderByDescending(x => x.ReparacionID))
                {
                    ddlReparacion.Items.Add(new ListItem(
                        "#" + r.ReparacionID + " - " + r.NombreEquipo + " (" + r.Estado + ")",
                        r.ReparacionID.ToString()));
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de reparaciones. Verifique la conexión con la base de datos.", false);
            }
        }

        // Fecha opcional: vacia = null; si el texto no es una fecha valida se devuelve una fecha
        // minima y el negocio la rechaza con un mensaje claro.
        private static DateTime? LeerFecha(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }

            DateTime fecha;
            return DateTime.TryParseExact(texto.Trim(), FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                ? fecha
                : DateTime.MinValue;
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int reparacionID;
            int.TryParse(ddlReparacion.SelectedValue, out reparacionID);

            DetalleReparacion detalle = new DetalleReparacion
            {
                DetalleID = int.Parse(hfDetalleID.Value),
                ReparacionID = reparacionID,
                Descripcion = txtDescripcion.Text,
                FechaInicio = LeerFecha(txtFechaInicio.Text),
                FechaFin = LeerFecha(txtFechaFin.Text)
            };

            string mensaje;
            bool ok = _detalleBLL.Guardar(detalle, out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarDetalles();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvDetalles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int detalleID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out detalleID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                DetalleReparacion detalle = _detalleBLL.Listar().FirstOrDefault(x => x.DetalleID == detalleID);
                if (detalle != null)
                {
                    CargarReparaciones();
                    hfDetalleID.Value = detalle.DetalleID.ToString();
                    ddlReparacion.SelectedValue = detalle.ReparacionID.ToString();
                    txtDescripcion.Text = detalle.Descripcion;
                    txtFechaInicio.Text = detalle.FechaInicio.HasValue ? detalle.FechaInicio.Value.ToString(FormatoFecha, CultureInfo.InvariantCulture) : string.Empty;
                    txtFechaFin.Text = detalle.FechaFin.HasValue ? detalle.FechaFin.Value.ToString(FormatoFecha, CultureInfo.InvariantCulture) : string.Empty;
                    lblTituloForm.Text = "Editar detalle";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _detalleBLL.Eliminar(detalleID, out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarDetalles();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfDetalleID.Value = "0";
            CargarReparaciones();
            txtDescripcion.Text = string.Empty;
            txtFechaInicio.Text = string.Empty;
            txtFechaFin.Text = string.Empty;
            lblTituloForm.Text = "Nuevo detalle";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
