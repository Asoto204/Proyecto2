using System;

namespace Proyecto2.Entidades
{
    public class DetalleReparacion
    {
        public int DetalleID { get; set; }
        public int ReparacionID { get; set; }
        public string Descripcion { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        // Texto de la reparacion ("#3 - Laptop - Dell Inspiron"); lo completa la pagina para mostrarlo en la tabla.
        public string ReparacionTexto { get; set; }
    }
}
