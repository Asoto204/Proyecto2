using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class DetalleReparacionBLL
    {
        private static readonly DateTime FechaMinimaSql = new DateTime(1753, 1, 1);

        private readonly DetalleReparacionDAL _dal;

        public DetalleReparacionBLL()
        {
            _dal = new DetalleReparacionDAL();
        }

        public List<DetalleReparacion> Listar()
        {
            return _dal.Listar();
        }

        // Si detalle.DetalleID == 0 inserta; si no, actualiza.
        public bool Guardar(DetalleReparacion detalle, out string mensaje)
        {
            if (!Validar(detalle, out mensaje))
            {
                return false;
            }

            try
            {
                if (detalle.DetalleID == 0)
                {
                    _dal.Insertar(detalle);
                    mensaje = "Detalle registrado correctamente.";
                }
                else
                {
                    _dal.Actualizar(detalle);
                    mensaje = "Detalle actualizado correctamente.";
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = violacion de llave foranea (la reparacion no existe)
                if (ex.Number == 547)
                {
                    mensaje = "La reparación seleccionada no es válida.";
                }
                else
                {
                    mensaje = "No se pudo guardar el detalle. Verifique la conexión con la base de datos.";
                }
                return false;
            }
        }

        public bool Eliminar(int detalleID, out string mensaje)
        {
            try
            {
                _dal.Eliminar(detalleID);
                mensaje = "Detalle eliminado correctamente.";
                return true;
            }
            catch (SqlException)
            {
                mensaje = "No se pudo eliminar el detalle.";
                return false;
            }
        }

        private bool Validar(DetalleReparacion detalle, out string mensaje)
        {
            mensaje = string.Empty;

            if (detalle == null || detalle.ReparacionID <= 0)
            {
                mensaje = "Debe seleccionar la reparación.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(detalle.Descripcion))
            {
                mensaje = "Debe ingresar la descripción del trabajo.";
                return false;
            }

            detalle.Descripcion = detalle.Descripcion.Trim();

            if (detalle.Descripcion.Length > 500)
            {
                mensaje = "La descripción no puede superar los 500 caracteres.";
                return false;
            }

            // Las fechas son opcionales; si se escriben deben ser validas para SQL Server.
            if ((detalle.FechaInicio.HasValue && detalle.FechaInicio.Value < FechaMinimaSql) ||
                (detalle.FechaFin.HasValue && detalle.FechaFin.Value < FechaMinimaSql))
            {
                mensaje = "Debe ingresar fechas válidas.";
                return false;
            }

            if (detalle.FechaInicio.HasValue && detalle.FechaFin.HasValue && detalle.FechaFin.Value < detalle.FechaInicio.Value)
            {
                mensaje = "La fecha de fin no puede ser anterior a la fecha de inicio.";
                return false;
            }

            return true;
        }
    }
}
