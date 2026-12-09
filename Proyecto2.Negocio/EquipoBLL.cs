using System.Collections.Generic;
using System.Data.SqlClient;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class EquipoBLL
    {
        private readonly EquipoDAL _dal;

        public EquipoBLL()
        {
            _dal = new EquipoDAL();
        }

        public List<Equipo> Listar()
        {
            return _dal.Listar();
        }

        // Si equipo.EquipoID == 0 inserta; si no, actualiza.
        public bool Guardar(Equipo equipo, out string mensaje)
        {
            if (!Validar(equipo, out mensaje))
            {
                return false;
            }

            try
            {
                if (equipo.EquipoID == 0)
                {
                    _dal.Insertar(equipo);
                    mensaje = "Equipo registrado correctamente.";
                }
                else
                {
                    _dal.Actualizar(equipo);
                    mensaje = "Equipo actualizado correctamente.";
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = violacion de llave foranea (el usuario no existe)
                if (ex.Number == 547)
                {
                    mensaje = "El usuario seleccionado no es válido.";
                }
                else
                {
                    mensaje = "No se pudo guardar el equipo. Verifique la conexión con la base de datos.";
                }
                return false;
            }
        }

        public bool Eliminar(int equipoID, out string mensaje)
        {
            try
            {
                _dal.Eliminar(equipoID);
                mensaje = "Equipo eliminado correctamente.";
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = el equipo tiene reparaciones asociadas
                if (ex.Number == 547)
                {
                    mensaje = "No se puede eliminar el equipo porque tiene reparaciones asociadas.";
                }
                else
                {
                    mensaje = "No se pudo eliminar el equipo.";
                }
                return false;
            }
        }

        private bool Validar(Equipo equipo, out string mensaje)
        {
            mensaje = string.Empty;

            if (equipo == null || string.IsNullOrWhiteSpace(equipo.TipoEquipo))
            {
                mensaje = "Debe ingresar el tipo de equipo.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(equipo.Modelo))
            {
                mensaje = "Debe ingresar el modelo.";
                return false;
            }

            equipo.TipoEquipo = equipo.TipoEquipo.Trim();
            equipo.Modelo = equipo.Modelo.Trim();

            if (equipo.TipoEquipo.Length > 80)
            {
                mensaje = "El tipo de equipo no puede superar los 80 caracteres.";
                return false;
            }

            if (equipo.Modelo.Length > 100)
            {
                mensaje = "El modelo no puede superar los 100 caracteres.";
                return false;
            }

            if (equipo.UsuarioID <= 0)
            {
                mensaje = "Debe seleccionar el usuario dueño del equipo.";
                return false;
            }

            return true;
        }
    }
}
