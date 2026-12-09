using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using Proyecto2.Entidades;
using Proyecto2.Negocio;

namespace Proyecto2
{
    public partial class Asignaciones : System.Web.UI.Page
    {
        private const string FormatoFecha = "yyyy-MM-dd";

        private readonly AsignacionBLL _asignacionBLL = new AsignacionBLL();
        private readonly ReparacionBLL _reparacionBLL = new ReparacionBLL();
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
                CargarReparaciones();
                CargarTecnicos();
                txtFecha.Text = DateTime.Today.ToString(FormatoFecha, CultureInfo.InvariantCulture);
                CargarAsignaciones();
            }
        }

        private void CargarAsignaciones()
        {
            try
            {
                List<Asignacion> lista = _asignacionBLL.Listar();

                // La tabla muestra la reparacion como "#3 - Laptop - Dell Inspiron".
                Dictionary<int, string> textos = _reparacionBLL.Listar()
                    .ToDictionary(r => r.ReparacionID, r => "#" + r.ReparacionID + " - " + r.NombreEquipo);

                foreach (Asignacion a in lista)
                {
                    string texto;
                    a.ReparacionTexto = textos.TryGetValue(a.ReparacionID, out texto) ? texto : "#" + a.ReparacionID;
                }

                gvAsignaciones.DataSource = lista;
                gvAsignaciones.DataBind();
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de asignaciones. Verifique la conexión con la base de datos.", false);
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

        // Lista de tecnicos: "Nombre (Especialidad)".
        private void CargarTecnicos()
        {
            ddlTecnico.Items.Clear();
            ddlTecnico.Items.Add(new ListItem("— Seleccione un técnico —", "0"));

            try
            {
                foreach (Tecnico t in _tecnicoBLL.Listar().OrderBy(x => x.Nombre))
                {
                    ddlTecnico.Items.Add(new ListItem(t.Nombre + " (" + t.Especialidad + ")", t.TecnicoID.ToString()));
                }
            }
            catch (Exception)
            {
                MostrarMensaje("No se pudo cargar la lista de técnicos. Verifique la conexión con la base de datos.", false);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            int reparacionID;
            int.TryParse(ddlReparacion.SelectedValue, out reparacionID);

            int tecnicoID;
            int.TryParse(ddlTecnico.SelectedValue, out tecnicoID);

            DateTime fecha;
            if (!DateTime.TryParseExact(txtFecha.Text, FormatoFecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                fecha = DateTime.MinValue; // el negocio lo rechaza con un mensaje claro
            }

            Asignacion asignacion = new Asignacion
            {
                AsignacionID = int.Parse(hfAsignacionID.Value),
                ReparacionID = reparacionID,
                TecnicoID = tecnicoID,
                FechaAsignacion = fecha
            };

            string mensaje;
            bool ok = _asignacionBLL.Guardar(asignacion, out mensaje);

            if (ok)
            {
                LimpiarFormulario();
                CargarAsignaciones();
            }

            MostrarMensaje(mensaje, ok);
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = string.Empty;
        }

        protected void gvAsignaciones_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int asignacionID;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out asignacionID))
            {
                return;
            }

            if (e.CommandName == "Editar")
            {
                Asignacion asignacion = _asignacionBLL.Listar().FirstOrDefault(x => x.AsignacionID == asignacionID);
                if (asignacion != null)
                {
                    CargarReparaciones();
                    CargarTecnicos();
                    hfAsignacionID.Value = asignacion.AsignacionID.ToString();
                    ddlReparacion.SelectedValue = asignacion.ReparacionID.ToString();
                    ddlTecnico.SelectedValue = asignacion.TecnicoID.ToString();
                    txtFecha.Text = asignacion.FechaAsignacion.ToString(FormatoFecha, CultureInfo.InvariantCulture);
                    lblTituloForm.Text = "Editar asignación";
                    lblMensaje.Text = string.Empty;
                }
            }
            else if (e.CommandName == "Eliminar")
            {
                string mensaje;
                bool ok = _asignacionBLL.Eliminar(asignacionID, out mensaje);

                if (ok)
                {
                    LimpiarFormulario();
                    CargarAsignaciones();
                }

                MostrarMensaje(mensaje, ok);
            }
        }

        private void LimpiarFormulario()
        {
            hfAsignacionID.Value = "0";
            CargarReparaciones();
            CargarTecnicos();
            txtFecha.Text = DateTime.Today.ToString(FormatoFecha, CultureInfo.InvariantCulture);
            lblTituloForm.Text = "Nueva asignación";
        }

        private void MostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "alert alert-success mt-3 mb-0" : "alert alert-danger mt-3 mb-0";
        }
    }
}
