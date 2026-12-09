using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Proyecto2.Datos;
using Proyecto2.Entidades;

namespace Proyecto2.Negocio
{
    public class UsuarioBLL
    {
        private readonly UsuarioDAL _usuarioDAL;

        public UsuarioBLL()
        {
            _usuarioDAL = new UsuarioDAL();
        }

        public Usuario ValidarLogin(string correoElectronico, string claveIngresada, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(correoElectronico) || string.IsNullOrWhiteSpace(claveIngresada))
            {
                mensajeError = "Debe ingresar el correo electrónico y la contraseña.";
                return null;
            }

            Usuario usuario;

            try
            {
                usuario = _usuarioDAL.ObtenerPorCorreo(correoElectronico.Trim());
            }
            catch (SqlException ex)
            {
                // 2812 = no existe el procedimiento almacenado (falta ejecutar el script SQL actualizado)
                if (ex.Number == 2812)
                {
                    mensajeError = "La base de datos no está actualizada. Ejecute el script SQL del proyecto e intente de nuevo.";
                }
                else
                {
                    mensajeError = "No se pudo conectar con la base de datos. Verifique que SQL Server esté en ejecución y el servidor indicado en Web.config.";
                }
                return null;
            }

            if (usuario == null)
            {
                mensajeError = "Correo electrónico o contraseña incorrectos.";
                return null;
            }

            if (!usuario.Activo)
            {
                mensajeError = "El usuario se encuentra inactivo.";
                return null;
            }

            if (!ClaveCoincide(usuario.ClaveHash, claveIngresada))
            {
                mensajeError = "Correo electrónico o contraseña incorrectos.";
                return null;
            }

            return usuario;
        }

        // Compara la clave escrita con la guardada en la base de datos.
        // - Si lo guardado es un hash SHA-256 (64 caracteres hexadecimales), solo se acepta
        //   la clave original: escribir el hash como contraseña NO permite entrar.
        // - Si lo guardado no tiene forma de hash, se trata de una clave antigua en texto
        //   plano y se compara tal cual (compatibilidad con registros viejos).
        public static bool ClaveCoincide(string claveGuardada, string claveIngresada)
        {
            if (string.IsNullOrEmpty(claveGuardada) || string.IsNullOrEmpty(claveIngresada))
            {
                return false;
            }

            bool guardadaEsHash = Regex.IsMatch(claveGuardada, "^[0-9a-fA-F]{64}$");

            if (guardadaEsHash)
            {
                return string.Equals(claveGuardada, GenerarSha256(claveIngresada), StringComparison.OrdinalIgnoreCase);
            }

            return string.Equals(claveGuardada, claveIngresada, StringComparison.Ordinal);
        }

        private static string GenerarSha256(string texto)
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
