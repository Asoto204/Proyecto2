using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class UsuarioMantenimientoBLL
    {
        private const int LargoMinimoClave = 4;

        private readonly UsuarioMantenimientoDAL _dal;

        public UsuarioMantenimientoBLL()
        {
            _dal = new UsuarioMantenimientoDAL();
        }

        public List<Usuario> Listar()
        {
            return _dal.Listar();
        }

        // Solo un administrador puede crear, modificar o eliminar usuarios.
        private const string MensajeSinPermiso = "No tiene permisos para administrar usuarios.";

        // Si usuario.UsuarioID == 0 inserta (la clave es obligatoria);
        // si no, actualiza (la clave es opcional: vacia = no cambiarla).
        // "actor" es el usuario que realiza la operacion (el de la sesion).
        public bool Guardar(Usuario usuario, string clave, Usuario actor, out string mensaje)
        {
            if (actor == null || !actor.EsAdministrador)
            {
                mensaje = MensajeSinPermiso;
                return false;
            }

            if (!Validar(usuario, clave, out mensaje))
            {
                return false;
            }

            try
            {
                if (usuario.UsuarioID != 0 && usuario.UsuarioID == actor.UsuarioID)
                {
                    // Un administrador no puede cambiarse a si mismo el rol: evita dejar
                    // el sistema sin ningun administrador.
                    Usuario propio = _dal.Listar().FirstOrDefault(u => u.UsuarioID == actor.UsuarioID);
                    if (propio != null)
                    {
                        usuario.Rol = propio.Rol;
                    }
                }

                if (usuario.UsuarioID == 0)
                {
                    _dal.Insertar(usuario, GenerarSha256(clave));
                    mensaje = "Usuario registrado correctamente.";
                }
                else
                {
                    string claveHash = string.IsNullOrEmpty(clave) ? null : GenerarSha256(clave);
                    usuario.Activo = true;
                    _dal.Actualizar(usuario, claveHash);
                    mensaje = "Usuario actualizado correctamente.";
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 2627 / 2601 = llave unica duplicada (correo ya registrado)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    mensaje = "Ya existe un usuario con ese correo electrónico.";
                }
                else
                {
                    mensaje = "No se pudo guardar el usuario. Verifique la conexión con la base de datos.";
                }
                return false;
            }
        }

        public bool Eliminar(int usuarioID, Usuario actor, out string mensaje)
        {
            if (actor == null || !actor.EsAdministrador)
            {
                mensaje = MensajeSinPermiso;
                return false;
            }

            if (usuarioID == actor.UsuarioID)
            {
                mensaje = "No puede eliminar el usuario con el que inició sesión.";
                return false;
            }

            try
            {
                _dal.Eliminar(usuarioID);
                mensaje = "Usuario eliminado correctamente.";
                return true;
            }
            catch (SqlException ex)
            {
                // 547 = el usuario tiene equipos asociados (llave foranea)
                if (ex.Number == 547)
                {
                    mensaje = "No se puede eliminar el usuario porque tiene equipos asociados. Elimine o reasigne sus equipos primero.";
                }
                else
                {
                    mensaje = "No se pudo eliminar el usuario.";
                }
                return false;
            }
        }

        private bool Validar(Usuario usuario, string clave, out string mensaje)
        {
            mensaje = string.Empty;

            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                mensaje = "Debe ingresar el nombre.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(usuario.CorreoElectronico))
            {
                mensaje = "Debe ingresar el correo electrónico.";
                return false;
            }

            // El rol debe ser uno de los dos permitidos; si viene vacio se asigna "Usuario".
            if (string.IsNullOrWhiteSpace(usuario.Rol))
            {
                usuario.Rol = Usuario.RolUsuario;
            }
            else if (string.Equals(usuario.Rol.Trim(), Usuario.RolAdministrador, StringComparison.OrdinalIgnoreCase))
            {
                usuario.Rol = Usuario.RolAdministrador;
            }
            else if (string.Equals(usuario.Rol.Trim(), Usuario.RolUsuario, StringComparison.OrdinalIgnoreCase))
            {
                usuario.Rol = Usuario.RolUsuario;
            }
            else
            {
                mensaje = "Seleccione un rol válido.";
                return false;
            }

            usuario.Nombre = usuario.Nombre.Trim();
            usuario.CorreoElectronico = usuario.CorreoElectronico.Trim();
            usuario.Telefono = string.IsNullOrWhiteSpace(usuario.Telefono) ? null : usuario.Telefono.Trim();

            if (usuario.Nombre.Length > 120)
            {
                mensaje = "El nombre no puede superar los 120 caracteres.";
                return false;
            }

            if (usuario.CorreoElectronico.Length > 150 || !CorreoValido(usuario.CorreoElectronico))
            {
                mensaje = "El correo electrónico no es válido.";
                return false;
            }

            if (usuario.Telefono != null && usuario.Telefono.Length > 25)
            {
                mensaje = "El teléfono no puede superar los 25 caracteres.";
                return false;
            }

            if (usuario.UsuarioID == 0 && string.IsNullOrEmpty(clave))
            {
                mensaje = "Debe ingresar una contraseña para el nuevo usuario.";
                return false;
            }

            if (!string.IsNullOrEmpty(clave) && clave.Length < LargoMinimoClave)
            {
                mensaje = "La contraseña debe tener al menos " + LargoMinimoClave + " caracteres.";
                return false;
            }

            return true;
        }

        private bool CorreoValido(string correo)
        {
            try
            {
                MailAddress direccion = new MailAddress(correo);
                return direccion.Address == correo;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Mismo formato que usa el login (UsuarioBLL): SHA-256 en hexadecimal minuscula.
        private string GenerarSha256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
