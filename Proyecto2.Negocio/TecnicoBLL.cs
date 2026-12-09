using System.Collections.Generic;
using System.Data.SqlClient;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class TecnicoBLL
    {
        private readonly TecnicoDAL _dal;

        public TecnicoBLL()
        {
            _dal = new TecnicoDAL();
        }

        public List<Tecnico> Listar()
        {
            return _dal.Listar();
        }

        // Si tecnico.TecnicoID == 0 inserta; si no, actualiza.
        public bool Guardar(Tecnico tecnico, out string mensaje)
        {
            if (!Validar(tecnico, out mensaje))
            {
                return false;
            }

            try
            {
                if (tecnico.TecnicoID == 0)
                {
                    _dal.Insertar(tecnico);
                    mensaje = "Técnico registrado correctamente.";
                }
                else
                {
                    _dal.Actualizar(tecnico);
                    mensaje = "Técnico actualizado correctamente.";
                }
                return true;
            }
            catch (SqlException)
            {
                mensaje = "No se pudo guardar el técnico. Verifique la conexión con la base de datos.";
                return false;
            }
        }

        public bool Eliminar(int tecnicoID, out string mensaje)
        {
            try
            {
                _dal.Eliminar(tecnicoID);
                mensaje = "Técnico eliminado correctamente.";
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = el tecnico tiene asignaciones asociadas
                if (ex.Number == 547)
                {
                    mensaje = "No se puede eliminar el técnico porque tiene asignaciones asociadas.";
                }
                else
                {
                    mensaje = "No se pudo eliminar el técnico.";
                }
                return false;
            }
        }

        private bool Validar(Tecnico tecnico, out string mensaje)
        {
            mensaje = string.Empty;

            if (tecnico == null || string.IsNullOrWhiteSpace(tecnico.Nombre))
            {
                mensaje = "Debe ingresar el nombre.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(tecnico.Especialidad))
            {
                mensaje = "Debe ingresar la especialidad.";
                return false;
            }

            tecnico.Nombre = tecnico.Nombre.Trim();
            tecnico.Especialidad = tecnico.Especialidad.Trim();

            // El procedimiento almacenado recibe el nombre con 100 caracteres.
            if (tecnico.Nombre.Length > 100)
            {
                mensaje = "El nombre no puede superar los 100 caracteres.";
                return false;
            }

            if (tecnico.Especialidad.Length > 100)
            {
                mensaje = "La especialidad no puede superar los 100 caracteres.";
                return false;
            }

            return true;
        }
    }
}
