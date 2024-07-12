namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioDTO
    {
        public Guid IdHorario { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public Guid IdDia { get; set; }
    }
}
