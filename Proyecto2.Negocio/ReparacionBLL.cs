using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class ReparacionBLL
    {
        private readonly ReparacionDAL _dal;

        public ReparacionBLL()
        {
            _dal = new ReparacionDAL();
        }

        public List<Reparacion> Listar()
        {
            return _dal.Listar();
        }

        // Si reparacion.ReparacionID == 0 inserta; si no, actualiza.
        public bool Guardar(Reparacion reparacion, out string mensaje)
        {
            if (!Validar(reparacion, out mensaje))
            {
                return false;
            }

            try
            {
                if (reparacion.ReparacionID == 0)
                {
                    _dal.Insertar(reparacion);
                    mensaje = "Reparación registrada correctamente.";
                }
                else
                {
                    _dal.Actualizar(reparacion);
                    mensaje = "Reparación actualizada correctamente.";
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = violacion de llave foranea (el equipo no existe)
                if (ex.Number == 547)
                {
                    mensaje = "El equipo seleccionado no es válido.";
                }
                else
                {
                    mensaje = "No se pudo guardar la reparación. Verifique la conexión con la base de datos.";
                }
                return false;
            }
        }

        public bool Eliminar(int reparacionID, out string mensaje)
        {
            try
            {
                _dal.Eliminar(reparacionID);
                mensaje = "Reparación eliminada correctamente.";
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = la reparacion tiene asignaciones o detalles asociados
                if (ex.Number == 547)
                {
                    mensaje = "No se puede eliminar la reparación porque tiene asignaciones o detalles asociados.";
                }
                else
                {
                    mensaje = "No se pudo eliminar la reparación.";
                }
                return false;
            }
        }

        private bool Validar(Reparacion reparacion, out string mensaje)
        {
            mensaje = string.Empty;

            if (reparacion == null || reparacion.EquipoID <= 0)
            {
                mensaje = "Debe seleccionar el equipo.";
                return false;
            }

            // El tipo DATETIME de SQL Server no acepta fechas anteriores a 1753.
            if (reparacion.FechaSolicitud < new DateTime(1753, 1, 1))
            {
                mensaje = "Debe ingresar una fecha de solicitud válida.";
                return false;
            }

            if (reparacion.FechaSolicitud.Date > DateTime.Today)
            {
                mensaje = "La fecha de solicitud no puede ser futura.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(reparacion.Estado))
            {
                mensaje = "Debe seleccionar el estado.";
                return false;
            }

            reparacion.Estado = reparacion.Estado.Trim();

            if (reparacion.Estado.Length > 40)
            {
                mensaje = "El estado no puede superar los 40 caracteres.";
                return false;
            }

            return true;
        }
    }
}
