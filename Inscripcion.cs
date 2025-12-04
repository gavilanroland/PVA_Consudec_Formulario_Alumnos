using System;

namespace TPFinal_PVA_Consudec
{
    public class Inscripcion
    {
        public int IdInscripcion { get; set; }
        public int IdEstudiante { get; set; }
        public int IdMateria { get; set; }
        public DateTime FechaInscripcion { get; set; }

        // Propiedades adicionales para mostrar información completa
        public string NombreEstudiante { get; set; } = string.Empty;
        public string ApellidoEstudiante { get; set; } = string.Empty;
        public string NombreMateria { get; set; } = string.Empty;
        public string Legajo { get; set; } = string.Empty;

        public Inscripcion()
        {
            FechaInscripcion = DateTime.Now;
        }
    }
}
