namespace TPFinal_PVA_Consudec
{
    public class Materia
    {
        public int IdMateria { get; set; }
        public string NombreMateria { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public string RequisitosPrevios { get; set; } = string.Empty;

        // Override de ToString para mostrar en ComboBox o ListBox
        public override string ToString()
        {
            return NombreMateria;
        }
    }
}