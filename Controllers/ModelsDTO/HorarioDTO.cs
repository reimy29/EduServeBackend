namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioDTO
    {
        public Guid IdHorario { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
        public Guid IdDia { get; set; }
    }
}
