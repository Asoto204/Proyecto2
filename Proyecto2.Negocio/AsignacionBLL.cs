using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class AsignacionBLL
    {
        private readonly AsignacionDAL _dal;

        public AsignacionBLL()
        {
            _dal = new AsignacionDAL();
        }

        public List<Asignacion> Listar()
        {
            return _dal.Listar();
        }

        // Si asignacion.AsignacionID == 0 inserta; si no, actualiza.
        public bool Guardar(Asignacion asignacion, out string mensaje)
        {
            if (!Validar(asignacion, out mensaje))
            {
                return false;
            }

            try
            {
                if (asignacion.AsignacionID == 0)
                {
                    _dal.Insertar(asignacion);
                    mensaje = "Asignación registrada correctamente.";
                }
                else
                {
                    _dal.Actualizar(asignacion);
                    mensaje = "Asignación actualizada correctamente.";
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = violacion de llave foranea (la reparacion o el tecnico no existen)
                if (ex.Number == 547)
                {
                    mensaje = "La reparación o el técnico seleccionado no es válido.";
                }
                else
                {
                    mensaje = "No se pudo guardar la asignación. Verifique la conexión con la base de datos.";
                }
                return false;
            }
        }

        public bool Eliminar(int asignacionID, out string mensaje)
        {
            try
            {
                _dal.Eliminar(asignacionID);
                mensaje = "Asignación eliminada correctamente.";
                return true;
            }
            catch (SqlException)
            {
                mensaje = "No se pudo eliminar la asignación.";
                return false;
            }
        }

        private bool Validar(Asignacion asignacion, out string mensaje)
        {
            mensaje = string.Empty;

            if (asignacion == null || asignacion.ReparacionID <= 0)
            {
                mensaje = "Debe seleccionar la reparación.";
                return false;
            }

            if (asignacion.TecnicoID <= 0)
            {
                mensaje = "Debe seleccionar el técnico.";
                return false;
            }

            // El tipo DATETIME de SQL Server no acepta fechas anteriores a 1753.
            if (asignacion.FechaAsignacion < new DateTime(1753, 1, 1))
            {
                mensaje = "Debe ingresar una fecha de asignación válida.";
                return false;
            }

            if (asignacion.FechaAsignacion.Date > DateTime.Today)
            {
                mensaje = "La fecha de asignación no puede ser futura.";
                return false;
            }

            return true;
        }
    }
}
