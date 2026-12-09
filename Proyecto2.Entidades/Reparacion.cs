using System;

namespace Proyecto2.Entidades
{
    public class Reparacion
    {
        // Estados que se ofrecen en la pagina. "Pendiente" es el valor por defecto de la tabla.
        public static readonly string[] EstadosPermitidos = { "Pendiente", "En proceso", "Completada", "Cancelada" };

        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public string TipoEquipo { get; set; }
        public string Modelo { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }

        // Texto que se muestra en la tabla: "Laptop - Dell Inspiron".
        public string NombreEquipo
        {
            get { return TipoEquipo + " - " + Modelo; }
        }
    }
}
