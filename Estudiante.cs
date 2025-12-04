namespace TPFinal_PVA_Consudec
{
    public class Estudiante
    {
        // El ID se usa para las operaciones de Consulta y Modificación
        public int IdEstudiante { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty; // Mapea a Numero_Identificacion en la DB
        public string Legajo { get; set; } = string.Empty;
    }
}
