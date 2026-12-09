using System;

namespace Proyecto2.Entidades
{
    public class Asignacion
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public string NombreTecnico { get; set; }
        public string Especialidad { get; set; }
        public DateTime FechaAsignacion { get; set; }

        // Texto de la reparacion ("#3 - Laptop - Dell Inspiron"); lo completa la pagina para mostrarlo en la tabla.
        public string ReparacionTexto { get; set; }
    }
}
