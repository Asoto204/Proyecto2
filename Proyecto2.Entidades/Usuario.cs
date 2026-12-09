using System;

namespace Proyecto2.Entidades
{
    public class Usuario
    {
        public const string RolAdministrador = "Administrador";
        public const string RolUsuario = "Usuario";

        public int UsuarioID { get; set; }
        public string Nombre { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }
        public string ClaveHash { get; set; }
        public bool Activo { get; set; }
        public string Rol { get; set; }

        public bool EsAdministrador
        {
            get { return string.Equals(Rol, RolAdministrador, StringComparison.OrdinalIgnoreCase); }
        }
    }
}
