namespace EduServer_Plataform.Application.Services.Command.Programa
{
    public class ProgramaModel
    {
        public Guid IdCategoria { get; set; }
        public Guid IdMateria { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaInicio{ get; set; }
        public DateTime FechaFin { get; set; }
    }
}
